package android.support.v4.media.session;

import android.media.MediaMetadata;
import android.media.session.MediaController;
import android.media.session.PlaybackState;
import android.os.Bundle;
import android.support.v4.media.MediaMetadataCompat;
import androidx.media.AudioAttributesCompat;
import java.lang.ref.WeakReference;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends MediaController.Callback {
    public final WeakReference a;

    public c(MediaControllerCompat.Callback callback) {
        this.a = new WeakReference(callback);
    }

    @Override // android.media.session.MediaController.Callback
    public final void onAudioInfoChanged(MediaController.PlaybackInfo playbackInfo) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.onAudioInfoChanged(new MediaControllerCompat.PlaybackInfo(playbackInfo.getPlaybackType(), AudioAttributesCompat.wrap(playbackInfo.getAudioAttributes()), playbackInfo.getVolumeControl(), playbackInfo.getMaxVolume(), playbackInfo.getCurrentVolume()));
        }
    }

    @Override // android.media.session.MediaController.Callback
    public final void onExtrasChanged(Bundle bundle) {
        MediaSessionCompat.ensureClassLoader(bundle);
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.onExtrasChanged(bundle);
        }
    }

    @Override // android.media.session.MediaController.Callback
    public final void onMetadataChanged(MediaMetadata mediaMetadata) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.onMetadataChanged(MediaMetadataCompat.fromMediaMetadata(mediaMetadata));
        }
    }

    @Override // android.media.session.MediaController.Callback
    public final void onPlaybackStateChanged(PlaybackState playbackState) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback == null || callback.c != null) {
            return;
        }
        callback.onPlaybackStateChanged(PlaybackStateCompat.fromPlaybackState(playbackState));
    }

    @Override // android.media.session.MediaController.Callback
    public final void onQueueChanged(List list) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.onQueueChanged(MediaSessionCompat.QueueItem.fromQueueItemList(list));
        }
    }

    @Override // android.media.session.MediaController.Callback
    public final void onQueueTitleChanged(CharSequence charSequence) {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.onQueueTitleChanged(charSequence);
        }
    }

    @Override // android.media.session.MediaController.Callback
    public final void onSessionDestroyed() {
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.onSessionDestroyed();
        }
    }

    @Override // android.media.session.MediaController.Callback
    public final void onSessionEvent(String str, Bundle bundle) {
        MediaSessionCompat.ensureClassLoader(bundle);
        MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) this.a.get();
        if (callback != null) {
            callback.onSessionEvent(str, bundle);
        }
    }
}
