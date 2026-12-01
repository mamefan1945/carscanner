package android.support.v4.media.session;

import android.app.Activity;
import android.app.PendingIntent;
import android.content.Context;
import android.media.MediaMetadata;
import android.media.session.MediaController;
import android.media.session.MediaSession;
import android.media.session.PlaybackState;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.os.IBinder;
import android.os.Message;
import android.os.RemoteException;
import android.os.ResultReceiver;
import android.support.v4.media.MediaDescriptionCompat;
import android.support.v4.media.MediaMetadataCompat;
import android.support.v4.media.RatingCompat;
import android.text.TextUtils;
import android.util.Log;
import android.view.KeyEvent;
import androidx.media.AudioAttributesCompat;
import defpackage.b2;
import defpackage.gi0;
import defpackage.jj1;
import defpackage.ky0;
import defpackage.ly0;
import defpackage.my0;
import defpackage.va2;
import defpackage.zg1;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class MediaControllerCompat {
    public static final String COMMAND_ADD_QUEUE_ITEM = "android.support.v4.media.session.command.ADD_QUEUE_ITEM";
    public static final String COMMAND_ADD_QUEUE_ITEM_AT = "android.support.v4.media.session.command.ADD_QUEUE_ITEM_AT";
    public static final String COMMAND_ARGUMENT_INDEX = "android.support.v4.media.session.command.ARGUMENT_INDEX";
    public static final String COMMAND_ARGUMENT_MEDIA_DESCRIPTION = "android.support.v4.media.session.command.ARGUMENT_MEDIA_DESCRIPTION";
    public static final String COMMAND_GET_EXTRA_BINDER = "android.support.v4.media.session.command.GET_EXTRA_BINDER";
    public static final String COMMAND_REMOVE_QUEUE_ITEM = "android.support.v4.media.session.command.REMOVE_QUEUE_ITEM";
    public static final String COMMAND_REMOVE_QUEUE_ITEM_AT = "android.support.v4.media.session.command.REMOVE_QUEUE_ITEM_AT";
    public final h a;
    public final MediaSessionCompat.Token b;
    public final Set c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class PlaybackInfo {
        public static final int PLAYBACK_TYPE_LOCAL = 1;
        public static final int PLAYBACK_TYPE_REMOTE = 2;
        public final int a;
        public final AudioAttributesCompat b;
        public final int c;
        public final int d;
        public final int e;

        public PlaybackInfo(int i, AudioAttributesCompat audioAttributesCompat, int i2, int i3, int i4) {
            this.a = i;
            this.b = audioAttributesCompat;
            this.c = i2;
            this.d = i3;
            this.e = i4;
        }

        public AudioAttributesCompat getAudioAttributes() {
            return this.b;
        }

        @Deprecated
        public int getAudioStream() {
            return this.b.getLegacyStreamType();
        }

        public int getCurrentVolume() {
            return this.e;
        }

        public int getMaxVolume() {
            return this.d;
        }

        public int getPlaybackType() {
            return this.a;
        }

        public int getVolumeControl() {
            return this.c;
        }
    }

    public MediaControllerCompat(Context context, MediaSessionCompat.Token token) {
        if (token == null) {
            jj1.h("sessionToken must not be null");
            throw null;
        }
        this.c = Collections.synchronizedSet(new HashSet());
        this.b = token;
        if (Build.VERSION.SDK_INT >= 29) {
            this.a = new i(context, token);
        } else {
            this.a = new h(context, token);
        }
    }

    public static void a(Bundle bundle, String str) {
        if (str == null) {
            return;
        }
        if (str.equals(MediaSessionCompat.ACTION_FOLLOW) || str.equals(MediaSessionCompat.ACTION_UNFOLLOW)) {
            if (bundle == null || !bundle.containsKey(MediaSessionCompat.ARGUMENT_MEDIA_ATTRIBUTE)) {
                jj1.h(b2.q("An extra field android.support.v4.media.session.ARGUMENT_MEDIA_ATTRIBUTE is required for this action ", str, "."));
            }
        }
    }

    public static MediaControllerCompat getMediaController(Activity activity) {
        Object tag = activity.getWindow().getDecorView().getTag(zg1.media_controller_compat_view_tag);
        if (tag instanceof MediaControllerCompat) {
            return (MediaControllerCompat) tag;
        }
        MediaController mediaController = activity.getMediaController();
        if (mediaController == null) {
            return null;
        }
        return new MediaControllerCompat(activity, MediaSessionCompat.Token.fromToken(mediaController.getSessionToken()));
    }

    public static void setMediaController(Activity activity, MediaControllerCompat mediaControllerCompat) {
        activity.getWindow().getDecorView().setTag(zg1.media_controller_compat_view_tag, mediaControllerCompat);
        activity.setMediaController(mediaControllerCompat != null ? new MediaController(activity, (MediaSession.Token) mediaControllerCompat.getSessionToken().getToken()) : null);
    }

    public void addQueueItem(MediaDescriptionCompat mediaDescriptionCompat, int i) {
        h hVar = this.a;
        if ((hVar.mControllerFwk.getFlags() & 4) == 0) {
            gi0.i("This session doesn't support queue management operations");
            return;
        }
        Bundle bundle = new Bundle();
        bundle.putParcelable(COMMAND_ARGUMENT_MEDIA_DESCRIPTION, mediaDescriptionCompat);
        bundle.putInt(COMMAND_ARGUMENT_INDEX, i);
        hVar.mControllerFwk.sendCommand(COMMAND_ADD_QUEUE_ITEM_AT, bundle, null);
    }

    public void adjustVolume(int i, int i2) {
        this.a.mControllerFwk.adjustVolume(i, i2);
    }

    public boolean dispatchMediaButtonEvent(KeyEvent keyEvent) {
        if (keyEvent != null) {
            return this.a.mControllerFwk.dispatchMediaButtonEvent(keyEvent);
        }
        jj1.h("KeyEvent may not be null");
        return false;
    }

    public Bundle getExtras() {
        return this.a.mControllerFwk.getExtras();
    }

    public long getFlags() {
        return this.a.mControllerFwk.getFlags();
    }

    public MediaMetadataCompat getMetadata() {
        MediaMetadata metadata = this.a.mControllerFwk.getMetadata();
        if (metadata != null) {
            return MediaMetadataCompat.fromMediaMetadata(metadata);
        }
        return null;
    }

    public String getPackageName() {
        return this.a.mControllerFwk.getPackageName();
    }

    public PlaybackInfo getPlaybackInfo() {
        MediaController.PlaybackInfo playbackInfo = this.a.mControllerFwk.getPlaybackInfo();
        if (playbackInfo != null) {
            return new PlaybackInfo(playbackInfo.getPlaybackType(), AudioAttributesCompat.wrap(playbackInfo.getAudioAttributes()), playbackInfo.getVolumeControl(), playbackInfo.getMaxVolume(), playbackInfo.getCurrentVolume());
        }
        return null;
    }

    public PlaybackStateCompat getPlaybackState() {
        h hVar = this.a;
        MediaSessionCompat.Token token = hVar.d;
        if (token.getExtraBinder() != null) {
            try {
                return token.getExtraBinder().getPlaybackState();
            } catch (RemoteException e) {
                Log.e("MediaControllerCompat", "Dead object in getPlaybackState.", e);
            }
        }
        PlaybackState playbackState = hVar.mControllerFwk.getPlaybackState();
        if (playbackState != null) {
            return PlaybackStateCompat.fromPlaybackState(playbackState);
        }
        return null;
    }

    public List<MediaSessionCompat.QueueItem> getQueue() {
        List<MediaSession.QueueItem> queue = this.a.mControllerFwk.getQueue();
        if (queue != null) {
            return MediaSessionCompat.QueueItem.fromQueueItemList(queue);
        }
        return null;
    }

    public CharSequence getQueueTitle() {
        return this.a.mControllerFwk.getQueueTitle();
    }

    public int getRatingType() {
        return this.a.mControllerFwk.getRatingType();
    }

    public int getRepeatMode() {
        MediaSessionCompat.Token token = this.a.d;
        if (token.getExtraBinder() == null) {
            return -1;
        }
        try {
            return token.getExtraBinder().getRepeatMode();
        } catch (RemoteException e) {
            Log.e("MediaControllerCompat", "Dead object in getRepeatMode.", e);
            return -1;
        }
    }

    public va2 getSession2Token() {
        return this.b.getSession2Token();
    }

    public PendingIntent getSessionActivity() {
        return this.a.mControllerFwk.getSessionActivity();
    }

    public Bundle getSessionInfo() {
        return this.a.getSessionInfo();
    }

    public MediaSessionCompat.Token getSessionToken() {
        return this.b;
    }

    public int getShuffleMode() {
        MediaSessionCompat.Token token = this.a.d;
        if (token.getExtraBinder() == null) {
            return -1;
        }
        try {
            return token.getExtraBinder().getShuffleMode();
        } catch (RemoteException e) {
            Log.e("MediaControllerCompat", "Dead object in getShuffleMode.", e);
            return -1;
        }
    }

    public TransportControls getTransportControls() {
        MediaController.TransportControls transportControls = this.a.mControllerFwk.getTransportControls();
        int i = Build.VERSION.SDK_INT;
        if (i >= 29) {
            return new my0(transportControls);
        }
        return i >= 24 ? new ly0(transportControls) : new ky0(transportControls);
    }

    public boolean isCaptioningEnabled() {
        MediaSessionCompat.Token token = this.a.d;
        if (token.getExtraBinder() == null) {
            return false;
        }
        try {
            return token.getExtraBinder().isCaptioningEnabled();
        } catch (RemoteException e) {
            Log.e("MediaControllerCompat", "Dead object in isCaptioningEnabled.", e);
            return false;
        }
    }

    public boolean isSessionReady() {
        return this.a.d.getExtraBinder() != null;
    }

    public void registerCallback(Callback callback, Handler handler) {
        if (callback == null) {
            jj1.h("callback must not be null");
            return;
        }
        if (!this.c.add(callback)) {
            Log.w("MediaControllerCompat", "the callback has already been registered");
            return;
        }
        if (handler == null) {
            handler = new Handler();
        }
        callback.b(handler);
        h hVar = this.a;
        hVar.mControllerFwk.registerCallback(callback.a, handler);
        synchronized (hVar.a) {
            if (hVar.d.getExtraBinder() != null) {
                g gVar = new g(callback);
                hVar.c.put(callback, gVar);
                callback.c = gVar;
                try {
                    hVar.d.getExtraBinder().registerCallbackListener(gVar);
                    callback.a(13, null, null);
                } catch (RemoteException e) {
                    Log.e("MediaControllerCompat", "Dead object in registerCallback.", e);
                }
            } else {
                callback.c = null;
                hVar.b.add(callback);
            }
        }
    }

    public void removeQueueItem(MediaDescriptionCompat mediaDescriptionCompat) {
        h hVar = this.a;
        if ((hVar.mControllerFwk.getFlags() & 4) == 0) {
            gi0.i("This session doesn't support queue management operations");
            return;
        }
        Bundle bundle = new Bundle();
        bundle.putParcelable(COMMAND_ARGUMENT_MEDIA_DESCRIPTION, mediaDescriptionCompat);
        hVar.mControllerFwk.sendCommand(COMMAND_REMOVE_QUEUE_ITEM, bundle, null);
    }

    @Deprecated
    public void removeQueueItemAt(int i) {
        MediaSessionCompat.QueueItem queueItem;
        List<MediaSessionCompat.QueueItem> queue = getQueue();
        if (queue == null || i < 0 || i >= queue.size() || (queueItem = queue.get(i)) == null) {
            return;
        }
        removeQueueItem(queueItem.getDescription());
    }

    public void sendCommand(String str, Bundle bundle, ResultReceiver resultReceiver) {
        if (TextUtils.isEmpty(str)) {
            jj1.h("command must neither be null nor empty");
        } else {
            this.a.mControllerFwk.sendCommand(str, bundle, resultReceiver);
        }
    }

    public void setVolumeTo(int i, int i2) {
        this.a.mControllerFwk.setVolumeTo(i, i2);
    }

    public void unregisterCallback(Callback callback) {
        if (callback == null) {
            jj1.h("callback must not be null");
        } else {
            if (!this.c.remove(callback)) {
                Log.w("MediaControllerCompat", "the callback has never been registered");
                return;
            }
            try {
                this.a.b(callback);
            } finally {
                callback.b(null);
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static abstract class Callback implements IBinder.DeathRecipient {
        public final c a = new c(this);
        public d b;
        public g c;

        public final void a(int i, Object obj, Bundle bundle) {
            d dVar = this.b;
            if (dVar != null) {
                Message messageObtainMessage = dVar.obtainMessage(i, obj);
                messageObtainMessage.setData(bundle);
                messageObtainMessage.sendToTarget();
            }
        }

        public final void b(Handler handler) {
            if (handler != null) {
                d dVar = new d(this, handler.getLooper());
                this.b = dVar;
                dVar.a = true;
            } else {
                d dVar2 = this.b;
                if (dVar2 != null) {
                    dVar2.a = false;
                    dVar2.removeCallbacksAndMessages(null);
                    this.b = null;
                }
            }
        }

        @Override // android.os.IBinder.DeathRecipient
        public void binderDied() {
            a(8, null, null);
        }

        public IMediaControllerCallback getIControllerCallback() {
            return this.c;
        }

        public void onSessionDestroyed() {
        }

        public void onSessionReady() {
        }

        public void onAudioInfoChanged(PlaybackInfo playbackInfo) {
        }

        public void onCaptioningEnabledChanged(boolean z) {
        }

        public void onExtrasChanged(Bundle bundle) {
        }

        public void onMetadataChanged(MediaMetadataCompat mediaMetadataCompat) {
        }

        public void onPlaybackStateChanged(PlaybackStateCompat playbackStateCompat) {
        }

        public void onQueueChanged(List<MediaSessionCompat.QueueItem> list) {
        }

        public void onQueueTitleChanged(CharSequence charSequence) {
        }

        public void onRepeatModeChanged(int i) {
        }

        public void onShuffleModeChanged(int i) {
        }

        public void onSessionEvent(String str, Bundle bundle) {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static abstract class TransportControls {

        @Deprecated
        public static final String EXTRA_LEGACY_STREAM_TYPE = "android.media.session.extra.LEGACY_STREAM_TYPE";

        public abstract void fastForward();

        public abstract void pause();

        public abstract void play();

        public abstract void playFromMediaId(String str, Bundle bundle);

        public abstract void playFromSearch(String str, Bundle bundle);

        public abstract void playFromUri(Uri uri, Bundle bundle);

        public abstract void prepare();

        public abstract void prepareFromMediaId(String str, Bundle bundle);

        public abstract void prepareFromSearch(String str, Bundle bundle);

        public abstract void prepareFromUri(Uri uri, Bundle bundle);

        public abstract void rewind();

        public abstract void seekTo(long j);

        public abstract void sendCustomAction(PlaybackStateCompat.CustomAction customAction, Bundle bundle);

        public abstract void sendCustomAction(String str, Bundle bundle);

        public abstract void setCaptioningEnabled(boolean z);

        public abstract void setRating(RatingCompat ratingCompat);

        public abstract void setRating(RatingCompat ratingCompat, Bundle bundle);

        public abstract void setRepeatMode(int i);

        public abstract void setShuffleMode(int i);

        public abstract void skipToNext();

        public abstract void skipToPrevious();

        public abstract void skipToQueueItem(long j);

        public abstract void stop();

        public void setPlaybackSpeed(float f) {
        }
    }

    public Object getMediaController() {
        return this.a.mControllerFwk;
    }

    public MediaControllerCompat(Context context, MediaSessionCompat mediaSessionCompat) {
        this(context, mediaSessionCompat.getSessionToken());
    }

    public void addQueueItem(MediaDescriptionCompat mediaDescriptionCompat) {
        h hVar = this.a;
        if ((hVar.mControllerFwk.getFlags() & 4) != 0) {
            Bundle bundle = new Bundle();
            bundle.putParcelable(COMMAND_ARGUMENT_MEDIA_DESCRIPTION, mediaDescriptionCompat);
            hVar.mControllerFwk.sendCommand(COMMAND_ADD_QUEUE_ITEM, bundle, null);
            return;
        }
        gi0.i("This session doesn't support queue management operations");
    }

    public void registerCallback(Callback callback) {
        registerCallback(callback, null);
    }
}
