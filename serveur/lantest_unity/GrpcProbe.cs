using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using LanTest.CommonPb;
using LanTest.FrontPb;
using Google.Protobuf;
using Grpc.Core;
using UnityEditor;
using UnityEngine;

public static class GrpcProbe
{
    private const string LogPath = @"E:\BattleAces_grpc_probe.log";

    public static void Run()
    {
        File.WriteAllText(LogPath, "GrpcProbe start " + DateTime.Now.ToString("O") + Environment.NewLine);
        Channel channel = null;
        AsyncDuplexStreamingCall<FrontServerConsumer, FrontClientConsumer> call = null;
        CancellationTokenSource cts = null;
        try
        {
            Append("native ext exists=" +
                File.Exists(Path.Combine(Application.dataPath, "Plugins/x86_64/grpc_csharp_ext.dll")));
            channel = new Channel("127.0.0.1:10148", ChannelCredentials.Insecure);
            Append("channel created state=" + channel.State);

            Marshaller<FrontServerConsumer> requestMarshaller = Marshallers.Create<FrontServerConsumer>(
                new Func<FrontServerConsumer, byte[]>(Serialize),
                new Func<byte[], FrontServerConsumer>(bytes => FrontServerConsumer.Parser.ParseFrom(bytes)));
            Marshaller<FrontClientConsumer> responseMarshaller = Marshallers.Create<FrontClientConsumer>(
                new Func<FrontClientConsumer, byte[]>(Serialize),
                new Func<byte[], FrontClientConsumer>(bytes => FrontClientConsumer.Parser.ParseFrom(bytes)));
            var method = new Method<FrontServerConsumer, FrontClientConsumer>(
                MethodType.DuplexStreaming,
                "front_pb.FrontService",
                "FrontConnection",
                requestMarshaller,
                responseMarshaller);
            Append("method=" + method.FullName);
            cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            CallInvoker invoker = channel.CreateCallInvoker();
            call = invoker.AsyncDuplexStreamingCall(method, null, new CallOptions(cancellationToken: cts.Token));
            Append("stream open");

            var login = new SteamLoginRequest
            {
                SteamLoginRequestData = new SteamLoginRequestData
                {
                    PlayerName = "EditorProbe",
                    PlayerHandle = new PlayerHandle { SteamId = 1111UL },
                },
            };
            var request = new FrontServerConsumer { SteamLoginRequest = login };
            call.RequestStream.WriteAsync(request).GetAwaiter().GetResult();
            Append("login sent steam_id=1111 name=EditorProbe");

            for (int i = 0; i < 20; i++)
            {
                bool moved = call.ResponseStream.MoveNext(cts.Token).GetAwaiter().GetResult();
                if (!moved)
                {
                    Append("response stream ended");
                    break;
                }
                FrontClientConsumer response = call.ResponseStream.Current;
                string kind = response.LoginResponse != null ? "login" :
                    response.Error != null ? "error" :
                    response.CreateLobbyResponse != null ? "create_lobby" :
                    response.LobbyStateNotification != null ? "lobby_state" :
                    response.CreateGameResponse != null ? "create_game" : "other";
                Append("response kind=" + kind + " size=" + response.CalculateSize());
                if (response.Error != null)
                {
                    Append("error=" + response.Error);
                }
                if (response.LoginResponse != null)
                {
                    LoginResponse loginResponse = response.LoginResponse;
                    Append("login ok profile=" +
                        (loginResponse.ProfileData == null ? "null" : loginResponse.ProfileData.Name) +
                        " id=" +
                        (loginResponse.ProfileData == null || loginResponse.ProfileData.Id == null
                            ? "null" : loginResponse.ProfileData.Id.ToString()) +
                        " env=" + loginResponse.EnvironmentName +
                        " front_handle=" +
                        (loginResponse.FrontHandle == null ? "null" : loginResponse.FrontHandle.Handle));
                    break;
                }
            }

            call.RequestStream.CompleteAsync().GetAwaiter().GetResult();
            Append("probe complete");
        }
        catch (Exception ex)
        {
            Append("EXCEPTION " + ex);
        }
        finally
        {
            try { call?.Dispose(); } catch { }
            try { cts?.Cancel(); } catch { }
            try { channel?.ShutdownAsync().Wait(3000); } catch (Exception ex) { Append("shutdown " + ex.Message); }
            Append("GrpcProbe end");
        }
    }

    private static byte[] Serialize<T>(T message) where T : IMessage
    {
        int size = message.CalculateSize();
        byte[] bytes = new byte[size];
        var stream = new CodedOutputStream(bytes);
        message.WriteTo(stream);
        stream.Flush();
        return bytes;
    }

    private static void Append(string text)
    {
        File.AppendAllText(LogPath, DateTime.Now.ToString("HH:mm:ss.fff") + " " + text + Environment.NewLine);
        Debug.Log("[GrpcProbe] " + text);
    }
}
