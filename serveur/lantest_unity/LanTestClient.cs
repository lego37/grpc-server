using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using LanTest.CommonPb;
using LanTest.FrontPb;
using LanTest.GamePb;
using UnityEngine;

/// <summary>
/// Minimal graphical LAN test client for FrontEmu. It uses its own generated
/// protobuf classes so it does not depend on the reconstructed RGame front end.
/// The panel is IMGUI on purpose: it works in editor play mode and in a Mono build
/// without requiring the (still broken) game UI startup path.
/// </summary>
public sealed class LanTestClient : MonoBehaviour
{
    private const string ServiceName = "front_pb.FrontService";
    private const string MethodName = "FrontConnection";

    private static readonly Marshaller<FrontServerConsumer> RequestMarshaller =
        Marshallers.Create<FrontServerConsumer>(
            new Func<FrontServerConsumer, byte[]>(Serialize),
            new Func<byte[], FrontServerConsumer>(bytes => FrontServerConsumer.Parser.ParseFrom(bytes)));

    private static readonly Marshaller<FrontClientConsumer> ResponseMarshaller =
        Marshallers.Create<FrontClientConsumer>(
            new Func<FrontClientConsumer, byte[]>(Serialize),
            new Func<byte[], FrontClientConsumer>(bytes => FrontClientConsumer.Parser.ParseFrom(bytes)));

    private static readonly Method<FrontServerConsumer, FrontClientConsumer> FrontConnectionMethod =
        new Method<FrontServerConsumer, FrontClientConsumer>(
            MethodType.DuplexStreaming,
            ServiceName,
            MethodName,
            RequestMarshaller,
            ResponseMarshaller);

    public bool showPanel = true;
    public bool drawBackground = true;
    public bool autoConnect;
    public bool autoSequence;
    public bool autoStart;
    public float autoDelay;
    public string logPath = @"E:\BattleAces_lan_client.log";
    public string host = "127.0.0.1";
    public string port = "10148";
    public string playerName = "EditorPlayer";
    public string steamId = "1111";
    public bool twoVTwo;
    public string deckUnits = "74,75";

    private Channel _channel;
    private AsyncDuplexStreamingCall<FrontServerConsumer, FrontClientConsumer> _call;
    private IClientStreamWriter<FrontServerConsumer> _requestStream;
    private IAsyncStreamReader<FrontClientConsumer> _responseStream;
    private CancellationTokenSource _cts;
    private Thread _readerThread;
    private Thread _writerThread;
    private readonly ConcurrentQueue<FrontServerConsumer> _outbox = new ConcurrentQueue<FrontServerConsumer>();
    private readonly ConcurrentQueue<string> _logQueue = new ConcurrentQueue<string>();
    private readonly ConcurrentQueue<Action> _mainActions = new ConcurrentQueue<Action>();
    private readonly List<string> _log = new List<string>();
    private Vector2 _logScroll;

    private bool _connected;
    private bool _loggedIn;
    private bool _inLobby;
    private bool _lobbyReady;
    private bool _gameStarted;
    private string _profileName = "";
    private string _profileId = "";
    private string _frontHandle = "";
    private string _gameEndpoint = "";
    private string _lastStatus = "";
    private int _memberCount;
    private int _gameMode;
    private Texture2D _backgroundTexture;
    private GUIStyle _lineStyle;
    private GUIStyle _logStyle;

    private void Start()
    {
        Application.runInBackground = true;
        ApplyCommandLine();
        AddLog("LAN test client ready. F2 toggles panel.");
        if (autoConnect)
        {
            Invoke(nameof(Connect), 1.0f);
        }
        if (autoSequence)
        {
            StartCoroutine(AutoSequenceRoutine());
        }
    }

    private IEnumerator AutoSequenceRoutine()
    {
        if (autoDelay > 0f)
        {
            yield return new WaitForSeconds(autoDelay);
        }
        float deadline = Time.realtimeSinceStartup + 20f;
        while (!_loggedIn && Time.realtimeSinceStartup < deadline)
        {
            yield return new WaitForSeconds(0.25f);
        }
        if (!_loggedIn)
        {
            AddLog("auto sequence: login timeout");
            yield break;
        }
        yield return new WaitForSeconds(1.0f);
        CreateLobby();
        yield return new WaitForSeconds(2.0f);
        Ready();
        if (autoStart)
        {
            int needed = twoVTwo ? 4 : 2;
            float startDeadline = Time.realtimeSinceStartup + 20f;
            while ((_memberCount < needed || !_lobbyReady) &&
                   Time.realtimeSinceStartup < startDeadline)
            {
                yield return new WaitForSeconds(0.25f);
            }
            AddLog("auto sequence: start wait members=" + _memberCount + "/" + needed +
                " ready=" + _lobbyReady);
            yield return new WaitForSeconds(0.6f);
            StartMatch();
        }
    }

    private void EnsureGuiStyles()
    {
        if (_lineStyle == null)
        {
            _lineStyle = new GUIStyle(GUI.skin.label)
            {
                wordWrap = false,
                clipping = TextClipping.Clip,
            };
        }
        if (_logStyle == null)
        {
            _logStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                wordWrap = false,
                clipping = TextClipping.Clip,
            };
        }
    }

    private void ApplyCommandLine()
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "-lanHost":
                    if (i + 1 < args.Length) host = args[++i];
                    break;
                case "-lanPort":
                    if (i + 1 < args.Length) port = args[++i];
                    break;
                case "-lanName":
                    if (i + 1 < args.Length) playerName = args[++i];
                    break;
                case "-lanSteam":
                    if (i + 1 < args.Length) steamId = args[++i];
                    break;
                case "-lanDeck":
                    if (i + 1 < args.Length) deckUnits = args[++i];
                    break;
                case "-lanLog":
                    if (i + 1 < args.Length) logPath = args[++i];
                    break;
                case "-lanDelay":
                    if (i + 1 < args.Length) float.TryParse(args[++i], NumberStyles.Float, CultureInfo.InvariantCulture, out autoDelay);
                    break;
                case "-lanAuto":
                    autoConnect = true;
                    break;
                case "-lanSequence":
                    autoSequence = true;
                    break;
                case "-lanStart":
                    autoStart = true;
                    break;
                case "-lan2v2":
                    twoVTwo = true;
                    break;
                case "-lanNoPanel":
                    showPanel = false;
                    break;
                case "-lanBackground":
                    drawBackground = true;
                    break;
            }
        }
    }

    private void Update()
    {
        while (_mainActions.TryDequeue(out Action action))
        {
            try { action(); }
            catch (Exception ex) { AddLog("main action: " + ex.Message); }
        }
        while (_logQueue.TryDequeue(out string line))
        {
            _log.Add(line);
            if (_log.Count > 120)
            {
                _log.RemoveAt(0);
            }
            _logScroll.y = float.MaxValue;
        }
    }

    private void OnDestroy()
    {
        CloseClient();
    }

    private void OnApplicationQuit()
    {
        CloseClient();
    }

    private void OnGUI()
    {
        EnsureGuiStyles();
        if (drawBackground)
        {
            if (_backgroundTexture == null)
            {
                _backgroundTexture = new Texture2D(1, 1);
                _backgroundTexture.SetPixel(0, 0, new Color(0.025f, 0.06f, 0.11f, 1f));
                _backgroundTexture.Apply();
            }
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _backgroundTexture,
                ScaleMode.StretchToFill);
        }

        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.F2)
        {
            showPanel = !showPanel;
            Event.current.Use();
        }
        if (!showPanel)
        {
            GUI.Label(new Rect(16, 12, 420, 24), "Battle Aces LAN test (F2)", _lineStyle);
            return;
        }

        float width = Mathf.Min(760f, Screen.width - 36f);
        GUILayout.BeginArea(new Rect(18, 18, width, Mathf.Min(820, Screen.height - 36)), GUI.skin.window);
        GUILayout.Label("BATTLE ACES // LAN TEST CLIENT", GUI.skin.box);
        GUILayout.Space(4);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Host", GUILayout.Width(55));
        host = GUILayout.TextField(host, GUILayout.Width(190));
        GUILayout.Label("Port", GUILayout.Width(38));
        port = GUILayout.TextField(port, GUILayout.Width(80));
        twoVTwo = GUILayout.Toggle(twoVTwo, "2v2", GUILayout.Width(55));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Name", GUILayout.Width(55));
        playerName = GUILayout.TextField(playerName, GUILayout.Width(190));
        GUILayout.Label("Steam", GUILayout.Width(48));
        steamId = GUILayout.TextField(steamId, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Deck", GUILayout.Width(55));
        deckUnits = GUILayout.TextField(deckUnits, GUILayout.Width(190));
        GUILayout.Label("(unit ids)", GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.Space(6);
        GUILayout.BeginHorizontal();
        GUI.enabled = !_connected;
        if (GUILayout.Button(_connected ? "Connected" : "Connect + Login", GUILayout.Height(28))) Connect();
        GUI.enabled = _connected;
        if (GUILayout.Button("Disconnect", GUILayout.Height(28))) CloseClient();
        GUI.enabled = true;
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUI.enabled = _connected && _loggedIn && !_inLobby;
        if (GUILayout.Button("Create/Join lobby", GUILayout.Height(28))) CreateLobby();
        GUI.enabled = _connected && _loggedIn && _inLobby;
        if (GUILayout.Button("Ready", GUILayout.Height(28))) Ready();
        if (GUILayout.Button("Start", GUILayout.Height(28))) StartMatch();
        GUI.enabled = _connected && _loggedIn && _inLobby;
        if (GUILayout.Button("Leave lobby", GUILayout.Height(28))) LeaveLobby();
        GUI.enabled = true;
        GUILayout.EndHorizontal();

        GUILayout.Space(6);
        GUILayout.Label("Status: " + (_connected ? "connected" : "disconnected") +
            " | login: " + (_loggedIn ? "yes" : "no") +
            " | lobby: " + (_inLobby ? _memberCount + " member(s)" : "no") +
            " | mode: " + (_gameMode == 2 ? "2v2" : "1v1"), _lineStyle);
        GUILayout.Label("Profile: " + (_loggedIn ? _profileName + " / " + _profileId + " / " + _frontHandle : "-"), _lineStyle);
        GUILayout.Label("Game: " + (_gameEndpoint.Length == 0 ? "-" : _gameEndpoint), _lineStyle);
        GUILayout.Label("Last: " + _lastStatus, _lineStyle);
        GUILayout.Space(4);

        GUILayout.Label("Log:");
        _logScroll = GUILayout.BeginScrollView(_logScroll, GUI.skin.box, GUILayout.Height(300));
        foreach (string line in _log)
        {
            GUILayout.Label(line, _logStyle);
        }
        GUILayout.EndScrollView();
        GUILayout.Label("F2: hide/show panel   |   " + host + ":" + port);
        GUILayout.EndArea();
    }

    public void Connect()
    {
        CloseClient();
        if (!int.TryParse(port, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedPort))
        {
            AddLog("invalid port");
            return;
        }
        try
        {
            _channel = new Channel(host + ":" + parsedPort, ChannelCredentials.Insecure);
            _cts = new CancellationTokenSource();
            _call = _channel.CreateCallInvoker().AsyncDuplexStreamingCall(
                FrontConnectionMethod, null, new CallOptions(cancellationToken: _cts.Token));
            _requestStream = _call.RequestStream;
            _responseStream = _call.ResponseStream;
            _connected = true;
            _loggedIn = false;
            _inLobby = false;
            _lastStatus = "stream opened";
            AddLog("channel " + host + ":" + parsedPort + " opened");

            _readerThread = new Thread(ReaderLoop) { IsBackground = true, Name = "LanTestReader" };
            _writerThread = new Thread(WriterLoop) { IsBackground = true, Name = "LanTestWriter" };
            _readerThread.Start();
            _writerThread.Start();

            SendLogin();
        }
        catch (Exception ex)
        {
            AddLog("connect failed: " + ex.Message);
            CloseClient();
        }
    }

    private void SendLogin()
    {
        if (!ulong.TryParse(steamId, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong steam))
        {
            AddLog("invalid steam id");
            return;
        }
        var request = new FrontServerConsumer
        {
            SteamLoginRequest = new SteamLoginRequest
            {
                SteamLoginRequestData = new SteamLoginRequestData
                {
                    PlayerName = playerName,
                    PlayerHandle = new PlayerHandle { SteamId = steam },
                },
            },
        };
        Enqueue(request);
        AddLog("login sent name=" + playerName + " steam=" + steam);
    }

    public void CreateLobby()
    {
        _gameStarted = false;
        if (!ulong.TryParse(steamId, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong steam))
        {
            AddLog("invalid steam id");
            return;
        }
        _gameMode = twoVTwo ? 2 : 1;
        var request = new FrontServerConsumer
        {
            CreateLobbyRequest = new CreateLobbyRequest
            {
                GameMode = twoVTwo ? GameMode.Mode2V2 : GameMode.Mode1V1,
                Rating = new MatchmakingRating { League = MatchmakingLeague.Iron },
                HostPlayer = MakePlayer(steam),
            },
        };
        Enqueue(request);
        AddLog("create/join lobby mode=" + (twoVTwo ? "2v2" : "1v1"));
    }

    public void Ready()
    {
        var action = new LobbyStateUpdateAction
        {
            ReadyToStart = new ReadyToStartLobbyGame { Deck = MakeDeck() },
        };
        SendLobbyAction(action, "ready");
    }

    public void StartMatch()
    {
        var action = new LobbyStateUpdateAction
        {
            StartGame = new TryStartLobbyGame { Deck = MakeDeck() },
        };
        SendLobbyAction(action, "start");
    }

    public void LeaveLobby()
    {
        var action = new LobbyStateUpdateAction
        {
            LeaveLobby = new LeaveLobby(),
        };
        SendLobbyAction(action, "leave");
        _gameStarted = false;
        Post(() =>
        {
            _inLobby = false;
            _lobbyReady = false;
            _memberCount = 0;
            _lastStatus = "leaving lobby";
        });
    }

    private void SendLobbyAction(LobbyStateUpdateAction action, string label)
    {
        if (!ulong.TryParse(steamId, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong steam))
        {
            AddLog("invalid steam id");
            return;
        }
        var request = new FrontServerConsumer
        {
            UpdateLobbyStateRequest = new UpdateLobbyStateRequest
            {
                PlayerHandle = MakePlayer(steam),
            },
        };
        request.UpdateLobbyStateRequest.UpdateActions.Add(action);
        Enqueue(request);
        AddLog("lobby action: " + label);
    }

    private PlayerHandleWithName MakePlayer(ulong steam)
    {
        return new PlayerHandleWithName
        {
            PlayerName = playerName,
            PlayerHandle = new PlayerHandle { SteamId = steam },
        };
    }

    private Deck MakeDeck()
    {
        var deck = new Deck();
        foreach (string part in deckUnits.Split(','))
        {
            if (uint.TryParse(part.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint unit))
            {
                deck.Units.Add(unit);
            }
        }
        return deck;
    }

    private void Enqueue(FrontServerConsumer message)
    {
        if (!_connected)
        {
            AddLog("cannot send: not connected");
            return;
        }
        _outbox.Enqueue(message);
    }

    private void WriterLoop()
    {
        try
        {
            while (_cts != null && !_cts.IsCancellationRequested)
            {
                if (_outbox.TryDequeue(out FrontServerConsumer message))
                {
                    try
                    {
                        _requestStream.WriteAsync(message).GetAwaiter().GetResult();
                        AddLog("sent " + DescribeRequest(message));
                    }
                    catch (Exception ex)
                    {
                        AddLog("write failed: " + ex.Message);
                        return;
                    }
                }
                else
                {
                    Thread.Sleep(10);
                }
            }
        }
        catch (Exception ex)
        {
            AddLog("writer stopped: " + ex.Message);
        }
    }

    private void ReaderLoop()
    {
        try
        {
            while (_cts != null && !_cts.IsCancellationRequested &&
                   _responseStream.MoveNext(_cts.Token).GetAwaiter().GetResult())
            {
                FrontClientConsumer message = _responseStream.Current;
                HandleResponse(message);
            }
            AddLog("response stream ended");
        }
        catch (RpcException ex)
        {
            AddLog("rpc ended: " + ex.Status);
        }
        catch (Exception ex)
        {
            AddLog("reader stopped: " + ex.Message);
        }
        finally
        {
            Post(() =>
            {
                _connected = false;
                _lastStatus = "disconnected";
            });
        }
    }

    private void HandleResponse(FrontClientConsumer message)
    {
        try
        {
            if (message.LoginResponse != null)
            {
                LoginResponse login = message.LoginResponse;
                string name = login.ProfileData == null ? playerName : login.ProfileData.Name;
                string id = login.ProfileData == null || login.ProfileData.Id == null
                    ? "?" : login.ProfileData.Id.ProfileId_;
                string handle = login.FrontHandle == null ? "?" : login.FrontHandle.Handle;
                Post(() =>
                {
                    _loggedIn = true;
                    _profileName = name;
                    _profileId = id;
                    _frontHandle = handle;
                    _lastStatus = "login ok";
                });
                AddLog("LOGIN ok name=" + name + " profile=" + id + " front=" + handle +
                    " env=" + login.EnvironmentName);
            }
            if (message.CreateLobbyResponse != null)
            {
                LobbyStateNotification notification = message.CreateLobbyResponse.LobbyState;
                ApplyLobby(notification == null ? null : notification.LobbyState, "create_lobby");
            }
            if (message.LobbyStateNotification != null)
            {
                ApplyLobby(message.LobbyStateNotification.LobbyState, "lobby_notification");
            }
            if (message.LobbyClosedNotification != null)
            {
                LobbyClosedNotification closed = message.LobbyClosedNotification;
                if (closed.ClosureType == LobbyCloseType.GameStart)
                {
                    _gameStarted = true;
                }
                Post(() =>
                {
                    _inLobby = false;
                    _lobbyReady = false;
                    _memberCount = 0;
                    _lastStatus = closed.ClosureType == LobbyCloseType.GameStart && _gameEndpoint.Length > 0
                        ? "game created"
                        : "lobby closed";
                });
                AddLog("lobby closed type=" + closed.ClosureType);
            }
            if (message.UpdateLobbyStateResponse != null)
            {
                AddLog("update_lobby_state ok");
            }
            if (message.CreateGameResponse != null)
            {
                _gameStarted = true;
                GameConnectionInfo game = message.CreateGameResponse.CreatedGame;
                string name = game != null && game.GameHandle != null ? game.GameHandle.GameName : "?";
                string endpoint = game == null ? "?" : game.Address + ":" + game.Port;
                Post(() =>
                {
                    _gameEndpoint = endpoint + " [" + name + "]";
                    _lastStatus = "game created";
                });
                AddLog("GAME CREATED " + name + " " + endpoint +
                    " mode=" + message.CreateGameResponse.GameMode);
            }
            if (message.Error != Error.Ok)
            {
                AddLog("ERROR " + message.Error);
                Post(() => _lastStatus = "error " + message.Error);
            }
            if (message.DisconnectNotification != null)
            {
                AddLog("server disconnect notification");
                Post(() => _lastStatus = "server disconnect");
            }
        }
        catch (Exception ex)
        {
            AddLog("handle response: " + ex.Message);
        }
    }

    private void ApplyLobby(LobbyState lobby, string source)
    {
        if (lobby == null)
        {
            AddLog(source + ": null lobby state");
            return;
        }
        if (_gameStarted)
        {
            AddLog(source + ": ignored stale lobby state after game start (" +
                lobby.LobbyStatus + ")");
            return;
        }
        int count = lobby.Members == null ? 0 : lobby.Members.Count;
        string host = lobby.HostHandle == null ? "?" : lobby.HostHandle.PlayerName;
        Post(() =>
        {
            _inLobby = true;
            _memberCount = count;
            _lobbyReady = lobby.LobbyStatus == LobbyStatus.GameReadyToStart;
            _gameMode = (int)lobby.GameMode;
            _lastStatus = source + " " + count + " member(s)";
        });
        AddLog(source + " status=" + lobby.LobbyStatus + " members=" + count + " host=" + host +
            " mode=" + lobby.GameMode);
        if (lobby.Members != null)
        {
            foreach (LobbyMember member in lobby.Members)
            {
                if (member.PlayerHandle == null) continue;
                AddLog("  member " + member.PlayerHandle.PlayerName +
                    " host=" + member.IsHost + " role=" + member.RoleSlot);
            }
        }
    }

    private void Post(Action action)
    {
        _mainActions.Enqueue(action);
    }

    private static readonly object LogFileLock = new object();

    private void AddLog(string line)
    {
        string text = DateTime.Now.ToString("HH:mm:ss") + "  [" + playerName + "] " + line;
        _logQueue.Enqueue(text);
        try
        {
            lock (LogFileLock)
            {
                File.AppendAllText(logPath, text + Environment.NewLine);
            }
        }
        catch
        {
            // Logging must never break the test client.
        }
    }

    private static string DescribeRequest(FrontServerConsumer message)
    {
        if (message.SteamLoginRequest != null) return "login";
        if (message.CreateLobbyRequest != null) return "create_lobby";
        if (message.UpdateLobbyStateRequest != null) return "update_lobby_state";
        return "request";
    }

    public void CloseClient()
    {
        try { _cts?.Cancel(); } catch { }
        try { _requestStream?.CompleteAsync().Wait(400); } catch { }
        try { _call?.Dispose(); } catch { }
        try { _channel?.ShutdownAsync().Wait(800); } catch { }
        _cts = null;
        _call = null;
        _requestStream = null;
        _responseStream = null;
        _channel = null;
        _outbox.Clear();
        _connected = false;
        _loggedIn = false;
        _inLobby = false;
        _lobbyReady = false;
        _gameStarted = false;
        _lastStatus = "disconnected";
    }

    private static byte[] Serialize<T>(T message) where T : Google.Protobuf.IMessage
    {
        int size = message.CalculateSize();
        byte[] bytes = new byte[size];
        var stream = new Google.Protobuf.CodedOutputStream(bytes);
        message.WriteTo(stream);
        stream.Flush();
        return bytes;
    }
}
