namespace PotatoVoiceHub
{
    public class VoiceHubOption
    {
        public string saveAudioPath;
        public string httpPort;
        public string saveAudioEncode;
        public string isClipboardPlay;
        public string isClipboardSaveAudio;

        /// <summary>A.I.VOICE2でセリフが反映されるまでの最大待ち時間(ms)。
        /// 固定待ちではなく、この時間まで反映をポーリングする上限として使う。
        /// 設定ファイルの互換のため名前はSendKeys時代のまま残している。</summary>
        public string aiv2SendKeysSleep;

        /// <summary>A.I.VOICE2でセリフを消すときに、文字数に上乗せして送る削除キーの数。</summary>
        public string aiv2DelCount;

        /// <summary>A.I.VOICE2で句読点を残したまま、文ごとに再生するかどうか。</summary>
        public string aiv2KeepPunctuation;

        /// <summary>A.I.VOICE2でセリフ投入後、再生開始前に待つ基本時間(ms)。
        /// Editor 2.15系で直前の文が再生される現象の回避用。</summary>
        public string aiv2PlayWaitBaseMs;

        /// <summary>A.I.VOICE2で再生開始前の待機時間に1文字あたりで上乗せする時間(ms)。
        /// 基本時間と両方0なら待機なし、これだけ0なら固定待機になる。</summary>
        public string aiv2PlayWaitPerCharMs;
    }
}
