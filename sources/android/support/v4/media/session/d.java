package android.support.v4.media.session;

import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.os.Message;
import android.support.v4.media.MediaMetadataCompat;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d extends Handler {
    public boolean a;
    public final /* synthetic */ MediaControllerCompat.Callback b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public d(MediaControllerCompat.Callback callback, Looper looper) {
        super(looper);
        this.b = callback;
        this.a = false;
    }

    @Override // android.os.Handler
    public final void handleMessage(Message message) {
        if (this.a) {
            int i = message.what;
            MediaControllerCompat.Callback callback = this.b;
            switch (i) {
                case 1:
                    Bundle data = message.getData();
                    MediaSessionCompat.ensureClassLoader(data);
                    callback.onSessionEvent((String) message.obj, data);
                    break;
                case 2:
                    callback.onPlaybackStateChanged((PlaybackStateCompat) message.obj);
                    break;
                case 3:
                    callback.onMetadataChanged((MediaMetadataCompat) message.obj);
                    break;
                case 4:
                    callback.onAudioInfoChanged((MediaControllerCompat.PlaybackInfo) message.obj);
                    break;
                case 5:
                    callback.onQueueChanged((List) message.obj);
                    break;
                case 6:
                    callback.onQueueTitleChanged((CharSequence) message.obj);
                    break;
                case 7:
                    Bundle bundle = (Bundle) message.obj;
                    MediaSessionCompat.ensureClassLoader(bundle);
                    callback.onExtrasChanged(bundle);
                    break;
                case 8:
                    callback.onSessionDestroyed();
                    break;
                case 9:
                    callback.onRepeatModeChanged(((Integer) message.obj).intValue());
                    break;
                case 11:
                    callback.onCaptioningEnabledChanged(((Boolean) message.obj).booleanValue());
                    break;
                case 12:
                    callback.onShuffleModeChanged(((Integer) message.obj).intValue());
                    break;
                case 13:
                    callback.onSessionReady();
                    break;
            }
        }
    }
}
