using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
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
/// Graphical LAN test client for FrontEmu. It uses its own generated protobuf
/// classes so it does not depend on the reconstructed RGame front end. The
/// panel is IMGUI on purpose: it works in editor play mode and in a Mono build
/// without requiring the (still broken) game UI startup path.
///
/// The panel is split into four tabs:
///   Lobby  - connection, custom lobby, roster, member actions, invitations;
///   Deck   - the eight unit ids sent to ready/start (and at login);
///   Replay - launches the retail client through lancer_battle_aces.ps1;
///   Log    - the live protocol log.
/// </summary>
public sealed class LanTestClient : MonoBehaviour
{
    private const string ServiceName = "front_pb.FrontService";
    private const string MethodName = "FrontConnection";
    private const string DefaultRetailDeck = "75,74,76,73,77,12,80,11";
    private static readonly string[] TabNames = { "Lobby", "Deck", "Replay", "Log" };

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
    public string replayLauncher = @"E:\Battle Aces (Beta)\work\serveur\frontemu\lancer_battle_aces.ps1";
    public string replayArgument = "dernier";

    private sealed class MemberView
    {
        public readonly ulong SteamId;
        public readonly string Name;
        public readonly bool IsHost;
        public readonly int Slot;
        public readonly LobbyRole Role;

        public MemberView(ulong steamId, string name, bool isHost, int slot, LobbyRole role)
        {
            SteamId = steamId;
            Name = name;
            IsHost = isHost;
            Slot = slot;
            Role = role;
        }
    }

    private sealed class ReplayEntry
    {
        public readonly string Path;
        public readonly string Name;
        public readonly string DateText;
        public readonly string SizeText;

        public ReplayEntry(string path, string name, string dateText, string sizeText)
        {
            Path = path;
            Name = name;
            DateText = dateText;
            SizeText = sizeText;
        }
    }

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
    private Vector2 _rosterScroll;
    private Vector2 _replayScroll;

    private bool _connected;
    private bool _loggedIn;
    private bool _inLobby;
    private bool _lobbyReady;
    private bool _gameStarted;
    private bool _isHost;
    private string _profileName = "";
    private string _profileId = "";
    private string _frontHandle = "";
    private string _gameEndpoint = "";
    private string _lastStatus = "";
    private string _hostName = "";
    private int _memberCount;
    private int _gameMode;
    private LobbyStatus _lobbyStatus = LobbyStatus.None;
    private ulong _selfSteamId;
    private List<MemberView> _members = new List<MemberView>();
    private readonly string[] _deckSlots = new string[8];
    private Texture2D _backgroundTexture;
    private GUIStyle _lineStyle;
    private GUIStyle _logStyle;
    private GUIStyle _smallStyle;
    private GUIStyle _leftButton;
    private int _tabIndex;

    private string _inviteTarget = "";
    private string _lastInviteStatus = "";
    private bool _hasIncomingInvite;
    private string _incomingInviteName = "";
    private ulong _incomingLeaderSteamId;
    private PartyType _incomingPartyType = PartyType.CustomLobby;
    private GameMode _incomingGameMode = GameMode.Mode1V1;

    private readonly List<ReplayEntry> _replays = new List<ReplayEntry>();
    private string _replayFolder = "";
    private string _replayStatus = "";

    private void Start()
    {
        Application.runInBackground = true;
        if (!Application.isEditor && (Screen.width < 1000 || Screen.height < 700))
        {
            Screen.SetResolution(1280, 900, FullScreenMode.Windowed);
        }
        ApplyCommandLine();
        SyncDeckSlotsFromUnits();
        RefreshReplays();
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
        if (_smallStyle == null)
        {
            _smallStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                wordWrap = false,
                clipping = TextClipping.Clip,
            };
        }
        if (_leftButton == null)
        {
            _leftButton = new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 11,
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
                case "-lanReplay":
                    if (i + 1 < args.Length) replayArgument = args[++i];
                    break;
                case "-lanReplayLauncher":
                    if (i + 1 < args.Length) replayLauncher = args[++i];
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
            if (_log.Count > 600)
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

        float width = Mathf.Min(1020f, Screen.width - 28f);
        float height = Mathf.Min(980f, Screen.height - 28f);
        GUILayout.BeginArea(new Rect(14, 14, width, height), GUI.skin.window);
        GUILayout.Label("BATTLE ACES // LAN TEST CLIENT", GUI.skin.box);
        GUILayout.Space(3);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Host", GUILayout.Width(42));
        host = GUILayout.TextField(host, GUILayout.Width(150));
        GUILayout.Label("Port", GUILayout.Width(36));
        port = GUILayout.TextField(port, GUILayout.Width(72));
        GUILayout.Label("Name", GUILayout.Width(42));
        playerName = GUILayout.TextField(playerName, GUILayout.Width(150));
        GUILayout.Label("Steam", GUILayout.Width(46));
        steamId = GUILayout.TextField(steamId, GUILayout.Width(112));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUI.enabled = !_connected;
        if (GUILayout.Button(_connected ? "Connected" : "Connect + Login", GUILayout.Height(28))) Connect();
        GUI.enabled = _connected;
        if (GUILayout.Button("Disconnect", GUILayout.Height(28))) CloseClient();
        GUI.enabled = true;
        GUILayout.Label(StatusBadge(), GUILayout.Width(230));
        GUILayout.EndHorizontal();

        GUILayout.Label("Profile: " + (_loggedIn ? _profileName + " / " + _profileId + " / " + _frontHandle : "-"), _lineStyle);
        GUILayout.Label("Lobby: " + LobbySummary(), _lineStyle);
        GUILayout.Label("Game: " + (_gameEndpoint.Length == 0 ? "-" : _gameEndpoint), _lineStyle);
        GUILayout.Label("Last: " + _lastStatus, _lineStyle);
        GUILayout.Space(3);
        _tabIndex = GUILayout.Toolbar(_tabIndex, TabNames);
        GUILayout.Space(2);

        switch (_tabIndex)
        {
            case 0:
                DrawLobbyTab();
                break;
            case 1:
                DrawDeckTab();
                break;
            case 2:
                DrawReplayTab();
                break;
            default:
                DrawLogTab(height);
                break;
        }

        GUILayout.EndArea();
    }

    private string StatusBadge()
    {
        if (!_connected)
        {
            return "offline";
        }
        if (!_loggedIn)
        {
            return "logging in...";
        }
        string label = "online as " + (_selfSteamId == 0UL ? steamId : _selfSteamId.ToString(CultureInfo.InvariantCulture));
        if (_isHost)
        {
            label += " (host)";
        }
        return label;
    }

    private string LobbySummary()
    {
        if (!_inLobby)
        {
            return "not in a lobby";
        }
        string text = _lobbyStatus + " / " + _memberCount + (_memberCount == 1 ? " member" : " members");
        if (!string.IsNullOrEmpty(_hostName))
        {
            text += " / host " + _hostName;
        }
        MemberView self = FindSelf();
        if (self != null)
        {
            text += " / my slot " + self.Slot;
        }
        return text;
    }

    private void DrawLobbyTab()
    {
        if (!_connected || !_loggedIn)
        {
            GUILayout.Label("Connect and log in first.");
            return;
        }

        GUILayout.BeginHorizontal();
        GUI.enabled = !_inLobby;
        twoVTwo = GUILayout.Toggle(twoVTwo, "2v2", GUILayout.Width(55));
        if (GUILayout.Button(_inLobby ? "Already in a lobby" : "Create / join " + (twoVTwo ? "2v2" : "1v1"), GUILayout.Height(28))) CreateLobby();
        GUI.enabled = _inLobby;
        if (GUILayout.Button("Leave lobby", GUILayout.Height(28))) LeaveLobby();
        GUI.enabled = true;
        GUILayout.Space(10);
        GUILayout.Label("Mode", GUILayout.Width(38));
        GUI.enabled = _inLobby && _isHost;
        if (GUILayout.Button("1v1", GUILayout.Width(56))) ChangeMode(GameMode.Mode1V1);
        if (GUILayout.Button("2v2", GUILayout.Width(56))) ChangeMode(GameMode.Mode2V2);
        GUI.enabled = true;
        GUILayout.Label(ModeName(_gameMode), GUILayout.Width(48));
        GUILayout.EndHorizontal();

        GUILayout.Label("Members (" + _members.Count + "/" + CapacityForMode() + "):");
        _rosterScroll = GUILayout.BeginScrollView(_rosterScroll, GUI.skin.box, GUILayout.Height(205f));
        if (_members.Count == 0)
        {
            GUILayout.Label("No lobby state yet.");
        }
        else
        {
            for (int i = 0; i < _members.Count; i++)
            {
                DrawMemberRow(_members[i]);
            }
        }
        GUILayout.EndScrollView();

        GUILayout.BeginHorizontal();
        GUI.enabled = _inLobby;
        if (GUILayout.Button("Ready (send deck)", GUILayout.Height(30))) Ready();
        GUI.enabled = _inLobby && _isHost;
        if (GUILayout.Button("Start game", GUILayout.Height(30))) StartMatch();
        GUI.enabled = _inLobby;
        if (GUILayout.Button("Leave", GUILayout.Height(30))) LeaveLobby();
        GUI.enabled = true;
        GUILayout.Label("Deck: " + DescribeDeck(), _lineStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(4);
        GUILayout.BeginHorizontal();
        GUILayout.Label("Invite (Steam ID)", GUILayout.Width(112));
        GUI.SetNextControlName("inviteTarget");
        _inviteTarget = GUILayout.TextField(_inviteTarget, GUILayout.Width(140));
        GUI.enabled = _inLobby;
        if (GUILayout.Button("Invite", GUILayout.Width(70))) InvitePlayer();
        if (GUILayout.Button("Cancel invite", GUILayout.Width(100))) CancelInvite();
        GUI.enabled = true;
        GUILayout.Label(_lastInviteStatus, _smallStyle);
        GUILayout.EndHorizontal();

        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return &&
            GUI.GetNameOfFocusedControl() == "inviteTarget")
        {
            InvitePlayer();
            Event.current.Use();
        }

        if (_hasIncomingInvite)
        {
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("INVITATION from " + _incomingInviteName + " (" +
                _incomingLeaderSteamId.ToString(CultureInfo.InvariantCulture) + ") / " +
                _incomingGameMode + " / " + _incomingPartyType);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Accept", GUILayout.Height(26))) AcceptInvite();
            if (GUILayout.Button("Decline", GUILayout.Height(26))) DeclineInvite();
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }
    }

    private void DrawMemberRow(MemberView member)
    {
        GUILayout.BeginHorizontal(GUI.skin.box);
        string prefix = member.SteamId == _selfSteamId ? "* " : "  ";
        GUILayout.Label(prefix + member.Name, GUILayout.Width(140));
        GUILayout.Label(member.SteamId.ToString(CultureInfo.InvariantCulture), GUILayout.Width(112));
        GUILayout.Label("slot " + member.Slot, GUILayout.Width(58));
        GUILayout.Label(member.IsHost ? "HOST" : member.Role.ToString(), GUILayout.Width(64));

        GUI.enabled = _isHost && !member.IsHost;
        if (GUILayout.Button("Promote", GUILayout.Width(70))) PromoteMember(member);
        GUI.enabled = _isHost && member.SteamId != _selfSteamId;
        if (GUILayout.Button("Kick", GUILayout.Width(52))) KickMember(member);
        if (GUILayout.Button("Swap", GUILayout.Width(52))) SwapWithMember(member);
        GUI.enabled = true;
        GUILayout.EndHorizontal();
    }

    private void DrawDeckTab()
    {
        GUILayout.Label("Deck - sent with Ready/Start and at login (eight unit ids expected).");
        GUILayout.Space(4);

        for (int row = 0; row < 2; row++)
        {
            GUILayout.BeginHorizontal();
            for (int col = 0; col < 4; col++)
            {
                int index = row * 4 + col;
                GUILayout.Label("U" + (index + 1), GUILayout.Width(24));
                _deckSlots[index] = GUILayout.TextField(_deckSlots[index] ?? "", GUILayout.Width(64));
                GUILayout.Space(8);
            }
            GUILayout.EndHorizontal();
        }

        UpdateDeckUnitsFromSlots();
        GUILayout.Space(6);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Retail preset")) SetDeck(DefaultRetailDeck);
        if (GUILayout.Button("Minimal 74,75")) SetDeck("74,75");
        if (GUILayout.Button("Minimal 76,77")) SetDeck("76,77");
        if (GUILayout.Button("Clear")) SetDeck("");
        GUILayout.EndHorizontal();

        int count = CountDeckUnits();
        GUILayout.Label("Active deck: " + DescribeDeck() +
            (count == 8 ? "   (ok)" : "   (warning: 8 expected)"), _lineStyle);
        GUILayout.Space(4);
        GUILayout.BeginHorizontal();
        GUI.enabled = _connected && _loggedIn && _inLobby;
        if (GUILayout.Button("Ready with this deck", GUILayout.Height(28))) Ready();
        GUI.enabled = true;
        GUILayout.Label("Unit ids come from FrontEmu's free rotation (all units by default).", _smallStyle);
        GUILayout.EndHorizontal();
        GUILayout.Label("Presets are sent as-is; empty slots are ignored by the server.", _smallStyle);
    }

    private void DrawReplayTab()
    {
        GUILayout.Label("Retail client launcher (real Steam + FrontEmu). Replay playback is scripted: no input is needed.", _lineStyle);
        GUILayout.Space(4);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Launcher", GUILayout.Width(64));
        replayLauncher = GUILayout.TextField(replayLauncher ?? "", GUILayout.Width(640));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Replay", GUILayout.Width(64));
        replayArgument = GUILayout.TextField(replayArgument ?? "", GUILayout.Width(420));
        if (GUILayout.Button("Latest", GUILayout.Width(70)))
        {
            replayArgument = "dernier";
            _replayStatus = "will launch the newest AutoSaveReplays file";
        }
        if (GUILayout.Button("Normal start", GUILayout.Width(96)))
        {
            replayArgument = "";
            _replayStatus = "will start the retail client without a replay";
        }
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Launch replay", GUILayout.Height(28))) LaunchReplay();
        if (GUILayout.Button("Launch game", GUILayout.Height(28))) LaunchGame();
        if (GUILayout.Button("Stop retail (+FrontEmu)", GUILayout.Height(28))) StopRetail();
        if (GUILayout.Button("Open replay folder", GUILayout.Height(28))) OpenReplayFolder();
        if (GUILayout.Button("Refresh list", GUILayout.Height(28))) RefreshReplays();
        GUILayout.EndHorizontal();

        GUILayout.Label(_replayStatus, _lineStyle);
        GUILayout.Label("Recent replays (" + _replays.Count + "):");
        _replayScroll = GUILayout.BeginScrollView(_replayScroll, GUI.skin.box, GUILayout.Height(250f));
        if (_replays.Count == 0)
        {
            GUILayout.Label("No .rep found in " + _replayFolder);
        }
        else
        {
            for (int i = 0; i < _replays.Count; i++)
            {
                ReplayEntry entry = _replays[i];
                GUILayout.BeginHorizontal();
                string label = entry.Path == replayArgument ? "> " + entry.Name : entry.Name;
                if (GUILayout.Button(label, _leftButton, GUILayout.Height(22)))
                {
                    replayArgument = entry.Path;
                    _replayStatus = "selected " + entry.Name;
                }
                GUILayout.Label(entry.DateText, GUILayout.Width(90));
                GUILayout.Label(entry.SizeText, GUILayout.Width(70));
                GUILayout.EndHorizontal();
            }
        }
        GUILayout.EndScrollView();
        GUILayout.Label("Tip: select a replay above or type 'dernier' for the newest file.", _smallStyle);
    }

    private void DrawLogTab(float windowHeight)
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Clear", GUILayout.Width(80)))
        {
            _log.Clear();
            _logScroll = Vector2.zero;
        }
        if (GUILayout.Button("Open log file", GUILayout.Width(120))) OpenPath(logPath);
        GUILayout.Label("lines: " + _log.Count, _lineStyle);
        GUILayout.EndHorizontal();

        float logHeight = Mathf.Max(160f, windowHeight - 300f);
        _logScroll = GUILayout.BeginScrollView(_logScroll, GUI.skin.box, GUILayout.Height(logHeight));
        for (int i = 0; i < _log.Count; i++)
        {
            GUILayout.Label(_log[i], _logStyle);
        }
        GUILayout.EndScrollView();
        GUILayout.Label("Log file: " + logPath, _smallStyle);
    }

    private int CapacityForMode()
    {
        return _gameMode == 2 ? 4 : 2;
    }

    private static string ModeName(int mode)
    {
        if (mode == 2) return "2v2";
        if (mode == 1) return "1v1";
        return "mode " + mode;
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
            _members = new List<MemberView>();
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
        var data = new SteamLoginRequestData
        {
            PlayerName = playerName,
            PlayerHandle = new PlayerHandle { SteamId = steam },
        };
        Deck deck = MakeDeck();
        if (deck.Units.Count > 0)
        {
            data.Deck = deck;
        }
        var request = new FrontServerConsumer
        {
            SteamLoginRequest = new SteamLoginRequest
            {
                SteamLoginRequestData = data,
            },
        };
        Enqueue(request);
        AddLog("login sent name=" + playerName + " steam=" + steam +
            " deck=" + deck.Units.Count + " unit(s)");
    }

    public void CreateLobby()
    {
        _gameStarted = false;
        ulong steam = SelfSteamId();
        if (steam == 0UL)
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
        Deck deck = MakeDeck();
        if (deck.Units.Count != 8)
        {
            AddLog("ready: warning, deck has " + deck.Units.Count + " unit(s) (8 expected)");
        }
        var action = new LobbyStateUpdateAction
        {
            ReadyToStart = new ReadyToStartLobbyGame { Deck = deck },
        };
        SendLobbyAction(action, "ready (" + deck.Units.Count + " units)");
    }

    public void StartMatch()
    {
        Deck deck = MakeDeck();
        var action = new LobbyStateUpdateAction
        {
            StartGame = new TryStartLobbyGame { Deck = deck },
        };
        SendLobbyAction(action, "start (" + deck.Units.Count + " units)");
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
            _members = new List<MemberView>();
            _isHost = false;
            _hostName = "";
            _lobbyStatus = LobbyStatus.None;
            _lastStatus = "leaving lobby";
        });
    }

    private void ChangeMode(GameMode mode)
    {
        if (_gameMode == (int)mode)
        {
            return;
        }
        var action = new LobbyStateUpdateAction
        {
            ChangeMode = new ChangeLobbyGameMode { NewMode = mode },
        };
        SendLobbyAction(action, "change_mode " + mode);
    }

    private void PromoteMember(MemberView member)
    {
        if (!_isHost || member == null || member.IsHost)
        {
            return;
        }
        var action = new LobbyStateUpdateAction
        {
            PromoteHost = new PromoteLobbyHost
            {
                NewHost = MakePlayer(member.SteamId, member.Name),
            },
        };
        SendLobbyAction(action, "promote " + member.Name);
    }

    private void KickMember(MemberView member)
    {
        if (!_isHost || member == null || member.SteamId == _selfSteamId)
        {
            return;
        }
        var action = new LobbyStateUpdateAction
        {
            KickMember = new KickLobbyMember
            {
                PlayerHandle = MakePlayer(member.SteamId, member.Name),
            },
        };
        SendLobbyAction(action, "kick " + member.Name);
    }

    private void SwapWithMember(MemberView member)
    {
        if (!_isHost || member == null || member.SteamId == _selfSteamId)
        {
            return;
        }
        MemberView self = FindSelf();
        if (self == null)
        {
            AddLog("swap: local player is not in the roster");
            return;
        }
        var action = new LobbyStateUpdateAction
        {
            UpdateMember = new UpdateLobbyMember
            {
                PlayerToChange = MakePlayer(member.SteamId, member.Name),
                RoleSlot = self.Slot,
                SwapWithPlayer = MakePlayer(self.SteamId, self.Name),
            },
        };
        SendLobbyAction(action, "swap " + member.Name + " with me (slot " + self.Slot + ")");
    }

    private void SendLobbyAction(LobbyStateUpdateAction action, string label)
    {
        ulong steam = SelfSteamId();
        if (steam == 0UL)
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

    private ulong SelfSteamId()
    {
        if (_selfSteamId != 0UL)
        {
            return _selfSteamId;
        }
        return ParseSteamIdOrZero(steamId);
    }

    private static ulong ParseSteamIdOrZero(string value)
    {
        if (ulong.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong parsed))
        {
            return parsed;
        }
        return 0UL;
    }

    private PlayerHandleWithName MakePlayer(ulong steam)
    {
        return MakePlayer(steam, playerName);
    }

    private static PlayerHandleWithName MakePlayer(ulong steam, string name)
    {
        return new PlayerHandleWithName
        {
            PlayerName = name ?? "",
            PlayerHandle = new PlayerHandle { SteamId = steam },
        };
    }

    private Deck MakeDeck()
    {
        var deck = new Deck();
        if (string.IsNullOrEmpty(deckUnits))
        {
            return deck;
        }
        foreach (string part in deckUnits.Split(','))
        {
            if (uint.TryParse(part.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint unit))
            {
                deck.Units.Add(unit);
            }
        }
        return deck;
    }

    private int CountDeckUnits()
    {
        int count = 0;
        if (string.IsNullOrEmpty(deckUnits))
        {
            return 0;
        }
        foreach (string part in deckUnits.Split(','))
        {
            if (uint.TryParse(part.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint _))
            {
                count++;
            }
        }
        return count;
    }

    private string DescribeDeck()
    {
        if (string.IsNullOrEmpty(deckUnits))
        {
            return "(empty)";
        }
        var parts = new List<string>();
        foreach (string part in deckUnits.Split(','))
        {
            string trimmed = part.Trim();
            if (trimmed.Length > 0)
            {
                parts.Add(trimmed);
            }
        }
        if (parts.Count == 0)
        {
            return "(empty)";
        }
        return string.Join(",", parts.ToArray()) + " (" + parts.Count + " unit(s))";
    }

    private void SyncDeckSlotsFromUnits()
    {
        for (int i = 0; i < _deckSlots.Length; i++)
        {
            _deckSlots[i] = "";
        }
        if (string.IsNullOrEmpty(deckUnits))
        {
            return;
        }
        string[] parts = deckUnits.Split(',');
        for (int i = 0; i < parts.Length && i < _deckSlots.Length; i++)
        {
            _deckSlots[i] = parts[i].Trim();
        }
    }

    private void UpdateDeckUnitsFromSlots()
    {
        bool any = false;
        string[] parts = new string[_deckSlots.Length];
        for (int i = 0; i < _deckSlots.Length; i++)
        {
            parts[i] = (_deckSlots[i] ?? "").Trim();
            if (parts[i].Length > 0)
            {
                any = true;
            }
        }
        string value = any ? string.Join(",", parts) : "";
        if (value != deckUnits)
        {
            deckUnits = value;
        }
    }

    private void SetDeck(string units)
    {
        deckUnits = units ?? "";
        SyncDeckSlotsFromUnits();
        AddLog("deck preset: " + DescribeDeck());
    }

    private void InvitePlayer()
    {
        if (!ulong.TryParse((_inviteTarget ?? "").Trim(), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out ulong target) || target == 0UL)
        {
            _lastInviteStatus = "invalid Steam ID";
            AddLog("invite: invalid steam id");
            return;
        }
        var request = new FrontServerConsumer
        {
            InvitePlayerToPartyRequest = new InvitePlayerToPartyRequest
            {
                PlayerHandle = new PlayerHandle { SteamId = target },
                FrontSender = MakePlayer(SelfSteamId()),
                SenderDeck = MakeDeck(),
                PartyType = PartyType.CustomLobby,
                GameMode = _gameMode == 2 ? GameMode.Mode2V2 : GameMode.Mode1V1,
            },
        };
        Enqueue(request);
        _lastInviteStatus = "invitation sent to " + target;
        AddLog("invite sent to " + target);
    }

    private void CancelInvite()
    {
        if (!ulong.TryParse((_inviteTarget ?? "").Trim(), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out ulong target) || target == 0UL)
        {
            _lastInviteStatus = "invalid Steam ID";
            AddLog("cancel invite: invalid steam id");
            return;
        }
        var request = new FrontServerConsumer
        {
            CancelInviteToPartyRequest = new CancelInviteToPartyRequest
            {
                PlayerHandle = new PlayerHandle { SteamId = target },
                FrontSender = MakePlayer(SelfSteamId()),
            },
        };
        Enqueue(request);
        _lastInviteStatus = "cancelling invitation to " + target;
        AddLog("cancel invite to " + target);
    }

    private void AcceptInvite()
    {
        var request = new FrontServerConsumer
        {
            PartyInviteReplyRequest = new PartyInviteReplyRequest
            {
                PartyLeaderHandle = new PlayerHandle { SteamId = _incomingLeaderSteamId },
                FrontSender = MakePlayer(SelfSteamId()),
                Accepted = true,
                Deck = MakeDeck(),
                PartyType = _incomingPartyType,
                GameMode = _incomingGameMode,
            },
        };
        Enqueue(request);
        _hasIncomingInvite = false;
        _lastInviteStatus = "accepting invitation from " + _incomingInviteName;
        AddLog("invite accepted from " + _incomingInviteName);
    }

    private void DeclineInvite()
    {
        var request = new FrontServerConsumer
        {
            PartyInviteReplyRequest = new PartyInviteReplyRequest
            {
                PartyLeaderHandle = new PlayerHandle { SteamId = _incomingLeaderSteamId },
                FrontSender = MakePlayer(SelfSteamId()),
                Accepted = false,
                Deck = MakeDeck(),
                PartyType = _incomingPartyType,
                GameMode = _incomingGameMode,
            },
        };
        Enqueue(request);
        _hasIncomingInvite = false;
        _lastInviteStatus = "declined invitation from " + _incomingInviteName;
        AddLog("invite declined from " + _incomingInviteName);
    }

    private MemberView FindSelf()
    {
        for (int i = 0; i < _members.Count; i++)
        {
            if (_members[i].SteamId == _selfSteamId)
            {
                return _members[i];
            }
        }
        return null;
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
                ulong assigned = login.ProfileData == null ? 0UL : login.ProfileData.SteamId;
                Post(() =>
                {
                    _loggedIn = true;
                    _profileName = name;
                    _profileId = id;
                    _frontHandle = handle;
                    _selfSteamId = assigned != 0UL ? assigned : ParseSteamIdOrZero(steamId);
                    _lastStatus = "login ok";
                });
                AddLog("LOGIN ok name=" + name + " profile=" + id + " front=" + handle +
                    " steam=" + assigned + " env=" + login.EnvironmentName);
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
                LobbyCloseType closure = closed.ClosureType;
                Post(() =>
                {
                    _inLobby = false;
                    _lobbyReady = false;
                    _memberCount = 0;
                    _members = new List<MemberView>();
                    _isHost = false;
                    _hostName = "";
                    _lobbyStatus = LobbyStatus.None;
                    if (closure == LobbyCloseType.GameStart)
                    {
                        _lastStatus = _gameEndpoint.Length > 0 ? "game created" : "starting game";
                    }
                    else if (closure == LobbyCloseType.Kicked)
                    {
                        _lastStatus = "KICKED from lobby";
                    }
                    else
                    {
                        _lastStatus = "lobby closed (" + closure + ")";
                    }
                });
                AddLog("lobby closed type=" + closed.ClosureType);
            }
            if (message.UpdateLobbyStateResponse != null)
            {
                LobbyStateNotification current = message.UpdateLobbyStateResponse.CurrentState;
                if (current != null)
                {
                    ApplyLobby(current.LobbyState, "update_state");
                }
                else
                {
                    AddLog("update_lobby_state ok");
                }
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
            if (message.InvitePlayerToPartyResponse != null)
            {
                InvitePlayerToPartyResponse response = message.InvitePlayerToPartyResponse;
                string name = response.PlayerHandle == null ? "?" : response.PlayerHandle.PlayerName;
                Post(() => _lastInviteStatus = "invitation sent (" + name + ")");
                AddLog("invite response for " + name + " expiry=" + response.ExpiryTimeUnixMilliseconds);
            }
            if (message.CancelInviteToPartyResponse != null)
            {
                Post(() => _lastInviteStatus = "invitation cancelled");
                AddLog("invite cancelled");
            }
            if (message.PartyInviteRequestNotification != null)
            {
                PartyInviteRequestNotification notification = message.PartyInviteRequestNotification;
                string name = notification.PlayerHandle == null ? "?" : notification.PlayerHandle.PlayerName;
                ulong leader = notification.PlayerHandle == null ||
                    notification.PlayerHandle.PlayerHandle == null
                    ? 0UL : notification.PlayerHandle.PlayerHandle.SteamId;
                PartyType partyType = notification.HasPartyType ? notification.PartyType : PartyType.CustomLobby;
                GameMode mode = notification.HasGameMode ? notification.GameMode : GameMode.Mode1V1;
                Post(() =>
                {
                    _hasIncomingInvite = true;
                    _incomingInviteName = name ?? "?";
                    _incomingLeaderSteamId = leader;
                    _incomingPartyType = partyType;
                    _incomingGameMode = mode;
                    _lastInviteStatus = "invitation from " + _incomingInviteName;
                    _lastStatus = "invited by " + _incomingInviteName;
                });
                AddLog("INVITE from " + name + " leader=" + leader +
                    " party=" + partyType + " mode=" + mode);
            }
            if (message.PartyInviteUpdateNotification != null)
            {
                PartyInviteUpdateNotification update = message.PartyInviteUpdateNotification;
                string name = update.PlayerHandle == null ? "?" : update.PlayerHandle.PlayerName;
                PartyInviteState state = update.InviteState;
                Post(() =>
                {
                    _lastInviteStatus = "invite " + state + " (" + name + ")";
                    if (state == PartyInviteState.Canceled || state == PartyInviteState.Declined)
                    {
                        _hasIncomingInvite = false;
                    }
                });
                AddLog("invite update " + state + " " + name);
            }
            if (message.PartyInviteReplyResponse != null)
            {
                PartyInviteReplyResponse response = message.PartyInviteReplyResponse;
                Post(() =>
                {
                    _hasIncomingInvite = false;
                    _lastInviteStatus = response.InParty ? "party joined" : "invitation refused";
                });
                AddLog("invite reply inParty=" + response.InParty +
                    " members=" + (response.Members == null ? 0 : response.Members.Count));
            }
            if (message.PartyDisbandedNotification != null)
            {
                Post(() =>
                {
                    _hasIncomingInvite = false;
                    _lastInviteStatus = "party disbanded";
                });
                AddLog("party disbanded");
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

        var members = new List<MemberView>();
        if (lobby.Members != null)
        {
            foreach (LobbyMember member in lobby.Members)
            {
                if (member.PlayerHandle == null || member.PlayerHandle.PlayerHandle == null)
                {
                    continue;
                }
                members.Add(new MemberView(
                    member.PlayerHandle.PlayerHandle.SteamId,
                    member.PlayerHandle.PlayerName ?? "?",
                    member.IsHost,
                    member.RoleSlot,
                    member.LobbyRole));
            }
        }

        int count = members.Count;
        string hostName = lobby.HostHandle == null ? "" : (lobby.HostHandle.PlayerName ?? "");
        LobbyStatus status = lobby.LobbyStatus;
        GameMode mode = lobby.GameMode;
        Post(() =>
        {
            _inLobby = true;
            _members = members;
            _memberCount = count;
            _lobbyStatus = status;
            _gameMode = (int)mode;
            _hostName = hostName;
            _lobbyReady = status == LobbyStatus.GameReadyToStart || status == LobbyStatus.GameStarting;
            if (mode == GameMode.Mode2V2)
            {
                twoVTwo = true;
            }
            else if (mode == GameMode.Mode1V1)
            {
                twoVTwo = false;
            }
            _isHost = false;
            for (int i = 0; i < members.Count; i++)
            {
                if (members[i].SteamId == _selfSteamId && members[i].IsHost)
                {
                    _isHost = true;
                }
            }
            _lastStatus = source + " " + status + " " + count + " member(s)";
        });

        AddLog(source + " status=" + status + " members=" + count + " host=" + hostName +
            " mode=" + mode);
        for (int i = 0; i < members.Count; i++)
        {
            AddLog("  member " + members[i].Name + " steam=" + members[i].SteamId +
                " host=" + members[i].IsHost + " slot=" + members[i].Slot +
                " role=" + members[i].Role);
        }
    }

    private void RefreshReplays()
    {
        _replayFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "AppData", "LocalLow", "Uncapped Games", "Battle Aces", "AutoSaveReplays");
        _replays.Clear();
        try
        {
            if (!Directory.Exists(_replayFolder))
            {
                _replayStatus = "replay folder not found: " + _replayFolder;
                return;
            }
            string[] files = Directory.GetFiles(_replayFolder, "*.rep");
            Array.Sort(files, delegate (string a, string b)
            {
                return File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a));
            });
            int count = Math.Min(30, files.Length);
            for (int i = 0; i < count; i++)
            {
                FileInfo info = new FileInfo(files[i]);
                _replays.Add(new ReplayEntry(
                    files[i],
                    info.Name,
                    info.LastWriteTime.ToString("dd/MM HH:mm"),
                    (info.Length / 1024) + " Ko"));
            }
            _replayStatus = files.Length + " replay(s) in AutoSaveReplays";
        }
        catch (Exception ex)
        {
            _replayStatus = "replay scan failed: " + ex.Message;
        }
    }

    private void LaunchReplay()
    {
        string argument = (replayArgument ?? "").Trim();
        if (argument.Length == 0)
        {
            argument = "dernier";
            replayArgument = argument;
        }
        RunLauncher("-Replay \"" + argument + "\"");
    }

    private void LaunchGame()
    {
        RunLauncher("");
    }

    private void StopRetail()
    {
        RunLauncher("-Stop");
    }

    private void RunLauncher(string extraArgs)
    {
        string launcher = (replayLauncher ?? "").Trim();
        if (launcher.Length == 0)
        {
            _replayStatus = "launcher path is empty";
            return;
        }
        if (!File.Exists(launcher))
        {
            _replayStatus = "launcher not found: " + launcher;
            AddLog("replay launcher not found: " + launcher);
            return;
        }
        string workingDirectory = Path.GetDirectoryName(launcher);
        if (string.IsNullOrEmpty(workingDirectory))
        {
            workingDirectory = Environment.CurrentDirectory;
        }
        try
        {
            ProcessStartInfo info;
            if (launcher.EndsWith(".bat", StringComparison.OrdinalIgnoreCase) ||
                launcher.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase))
            {
                info = new ProcessStartInfo("cmd.exe",
                    "/c \"\"" + launcher + "\" " + extraArgs + "\"");
            }
            else
            {
                info = new ProcessStartInfo("powershell.exe",
                    "-NoProfile -ExecutionPolicy Bypass -File \"" + launcher + "\" " + extraArgs);
            }
            info.WorkingDirectory = workingDirectory;
            info.UseShellExecute = false;
            info.CreateNoWindow = true;
            Process process = Process.Start(info);
            string suffix = process == null ? "" : " (pid " + process.Id + ")";
            _replayStatus = "launched" + suffix + ": " + (extraArgs.Length == 0 ? "normal start" : extraArgs);
            AddLog("retail launcher: " + (extraArgs.Length == 0 ? "normal start" : extraArgs) + suffix);
        }
        catch (Exception ex)
        {
            _replayStatus = "launch failed: " + ex.Message;
            AddLog("retail launcher failed: " + ex.Message);
        }
    }

    private void OpenReplayFolder()
    {
        if (!Directory.Exists(_replayFolder))
        {
            _replayStatus = "replay folder not found: " + _replayFolder;
            return;
        }
        OpenPath(_replayFolder);
    }

    private void OpenPath(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            AddLog("open failed: " + ex.Message);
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
        if (message.InvitePlayerToPartyRequest != null) return "invite_player";
        if (message.CancelInviteToPartyRequest != null) return "cancel_invite";
        if (message.PartyInviteReplyRequest != null) return "invite_reply";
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
        _isHost = false;
        _selfSteamId = 0UL;
        _memberCount = 0;
        _members = new List<MemberView>();
        _hasIncomingInvite = false;
        _lobbyStatus = LobbyStatus.None;
        _hostName = "";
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
