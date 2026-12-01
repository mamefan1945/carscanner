package android.support.v4.media.session;

import android.os.Bundle;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class e extends IMediaControllerCallback.Stub {
    public final WeakReference a;

    public e(MediaControllerCompat.Callback callback) {
        this.a = new WeakReference(callback);
    }

    @Override // android.support.v4.media.session.IMediaControllerCallback.Stub, android.support.v4.media.session.IMediaControllerCallback
    public final void onCaptioningEnabledChanged(boolean z) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.a(11, Boolean.valueOf(z), null);
        }
    }

    @Override // android.support.v4.media.session.IMediaControllerCallback.Stub
    public final void onEvent(String str, Bundle bundle) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.a(1, str, bundle);
        }
    }

    @Override // android.support.v4.media.session.IMediaControllerCallback.Stub, android.support.v4.media.session.IMediaControllerCallback
    public final void onPlaybackStateChanged(PlaybackStateCompat playbackStateCompat) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.a(2, playbackStateCompat, null);
        }
    }

    @Override // android.support.v4.media.session.IMediaControllerCallback.Stub, android.support.v4.media.session.IMediaControllerCallback
    public final void onRepeatModeChanged(int i) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.a(9, Integer.valueOf(i), null);
        }
    }

    @Override // android.support.v4.media.session.IMediaControllerCallback.Stub
    public final void onSessionReady() {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.a(13, null, null);
        }
    }

    @Override // android.support.v4.media.session.IMediaControllerCallback.Stub, android.support.v4.media.session.IMediaControllerCallback
    public final void onShuffleModeChanged(int i) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.a(12, Integer.valueOf(i), null);
        }
    }

    @Override // android.support.v4.media.session.IMediaControllerCallback.Stub
    public final void onShuffleModeChangedRemoved(boolean z) {
    }
}
