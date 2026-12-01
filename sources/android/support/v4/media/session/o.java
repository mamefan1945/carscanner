package android.support.v4.media.session;

import android.app.PendingIntent;
import android.net.Uri;
import android.os.Binder;
import android.os.Bundle;
import android.os.SystemClock;
import android.support.v4.media.MediaDescriptionCompat;
import android.support.v4.media.MediaMetadataCompat;
import android.support.v4.media.RatingCompat;
import android.view.KeyEvent;
import androidx.core.view.PointerIconCompat;
import androidx.media.MediaSessionManager;
import java.util.List;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o extends IMediaSession.Stub {
    public final AtomicReference a;

    public o(p pVar) {
        this.a = new AtomicReference(pVar);
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void addQueueItem(MediaDescriptionCompat mediaDescriptionCompat) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void addQueueItemAt(MediaDescriptionCompat mediaDescriptionCompat, int i) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void adjustVolume(int i, int i2, String str) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void fastForward() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final Bundle getExtras() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final long getFlags() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final PendingIntent getLaunchPendingIntent() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final MediaMetadataCompat getMetadata() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final String getPackageName() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub, android.support.v4.media.session.IMediaSession
    public final PlaybackStateCompat getPlaybackState() {
        long j;
        p pVar = (p) this.a.get();
        if (pVar == null) {
            return null;
        }
        PlaybackStateCompat playbackStateCompat = pVar.g;
        MediaMetadataCompat mediaMetadataCompat = pVar.i;
        if (playbackStateCompat != null) {
            long j2 = -1;
            if (playbackStateCompat.getPosition() != -1 && (playbackStateCompat.getState() == 3 || playbackStateCompat.getState() == 4 || playbackStateCompat.getState() == 5)) {
                long lastPositionUpdateTime = playbackStateCompat.getLastPositionUpdateTime();
                if (lastPositionUpdateTime > 0) {
                    long jElapsedRealtime = SystemClock.elapsedRealtime();
                    long position = playbackStateCompat.getPosition() + ((long) (playbackStateCompat.getPlaybackSpeed() * (jElapsedRealtime - lastPositionUpdateTime)));
                    if (mediaMetadataCompat != null && mediaMetadataCompat.containsKey(MediaMetadataCompat.METADATA_KEY_DURATION)) {
                        j2 = mediaMetadataCompat.getLong(MediaMetadataCompat.METADATA_KEY_DURATION);
                    }
                    if (j2 < 0 || position <= j2) {
                        j = position < 0 ? 0L : position;
                    } else {
                        j = j2;
                    }
                    return new PlaybackStateCompat.Builder(playbackStateCompat).setState(playbackStateCompat.getState(), j, playbackStateCompat.getPlaybackSpeed(), jElapsedRealtime).build();
                }
            }
        }
        return playbackStateCompat;
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final List getQueue() {
        return null;
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final CharSequence getQueueTitle() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final int getRatingType() {
        p pVar = (p) this.a.get();
        if (pVar != null) {
            return pVar.j;
        }
        return 0;
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub, android.support.v4.media.session.IMediaSession
    public final int getRepeatMode() {
        p pVar = (p) this.a.get();
        if (pVar != null) {
            return pVar.l;
        }
        return -1;
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub, android.support.v4.media.session.IMediaSession
    public final Bundle getSessionInfo() {
        p pVar = (p) this.a.get();
        if (pVar == null || pVar.e == null) {
            return null;
        }
        return new Bundle(pVar.e);
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub, android.support.v4.media.session.IMediaSession
    public final int getShuffleMode() {
        p pVar = (p) this.a.get();
        if (pVar != null) {
            return pVar.m;
        }
        return -1;
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final String getTag() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final ParcelableVolumeInfo getVolumeAttributes() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub, android.support.v4.media.session.IMediaSession
    public final boolean isCaptioningEnabled() {
        p pVar = (p) this.a.get();
        return pVar != null && pVar.k;
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final boolean isShuffleModeEnabledRemoved() {
        return false;
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final boolean isTransportControlEnabled() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void next() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void pause() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void play() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void playFromMediaId(String str, Bundle bundle) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void playFromSearch(String str, Bundle bundle) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void playFromUri(Uri uri, Bundle bundle) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void prepare() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void prepareFromMediaId(String str, Bundle bundle) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void prepareFromSearch(String str, Bundle bundle) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void prepareFromUri(Uri uri, Bundle bundle) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void previous() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void rate(RatingCompat ratingCompat) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void rateWithExtras(RatingCompat ratingCompat, Bundle bundle) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub, android.support.v4.media.session.IMediaSession
    public final void registerCallbackListener(IMediaControllerCallback iMediaControllerCallback) {
        p pVar = (p) this.a.get();
        if (pVar == null) {
            return;
        }
        int callingPid = Binder.getCallingPid();
        int callingUid = Binder.getCallingUid();
        pVar.f.register(iMediaControllerCallback, new MediaSessionManager.RemoteUserInfo(MediaSessionManager.RemoteUserInfo.LEGACY_CONTROLLER, callingPid, callingUid));
        synchronized (pVar.d) {
            r rVar = pVar.o;
            if (rVar != null) {
                rVar.obtainMessage(1001, callingPid, callingUid).sendToTarget();
            }
        }
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void removeQueueItem(MediaDescriptionCompat mediaDescriptionCompat) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void removeQueueItemAt(int i) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void rewind() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void seekTo(long j) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void sendCustomAction(String str, Bundle bundle) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final boolean sendMediaButton(KeyEvent keyEvent) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void setCaptioningEnabled(boolean z) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void setPlaybackSpeed(float f) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void setRepeatMode(int i) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void setShuffleMode(int i) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void setVolumeTo(int i, int i2, String str) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void skipToQueueItem(long j) {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void stop() {
        throw new AssertionError();
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub, android.support.v4.media.session.IMediaSession
    public final void unregisterCallbackListener(IMediaControllerCallback iMediaControllerCallback) {
        p pVar = (p) this.a.get();
        if (pVar == null) {
            return;
        }
        pVar.f.unregister(iMediaControllerCallback);
        int callingPid = Binder.getCallingPid();
        int callingUid = Binder.getCallingUid();
        synchronized (pVar.d) {
            r rVar = pVar.o;
            if (rVar != null) {
                rVar.obtainMessage(PointerIconCompat.TYPE_HAND, callingPid, callingUid).sendToTarget();
            }
        }
    }

    @Override // android.support.v4.media.session.IMediaSession.Stub
    public final void setShuffleModeEnabledRemoved(boolean z) {
    }
}
