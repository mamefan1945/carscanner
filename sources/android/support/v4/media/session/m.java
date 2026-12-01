package android.support.v4.media.session;

import android.content.Intent;
import android.media.Rating;
import android.media.session.MediaSession;
import android.net.Uri;
import android.os.BadParcelableException;
import android.os.Build;
import android.os.Bundle;
import android.os.ResultReceiver;
import android.support.v4.media.MediaDescriptionCompat;
import android.support.v4.media.RatingCompat;
import android.text.TextUtils;
import android.util.Log;
import androidx.media.MediaSessionManager;
import androidx.versionedparcelable.ParcelImpl;
import defpackage.va2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m extends MediaSession.Callback {
    public final /* synthetic */ MediaSessionCompat.Callback a;

    public m(MediaSessionCompat.Callback callback) {
        this.a = callback;
    }

    public static void b(p pVar) {
        if (Build.VERSION.SDK_INT >= 28) {
            return;
        }
        String strF = pVar.f();
        if (TextUtils.isEmpty(strF)) {
            strF = MediaSessionManager.RemoteUserInfo.LEGACY_CONTROLLER;
        }
        pVar.b(new MediaSessionManager.RemoteUserInfo(strF, -1, -1));
    }

    public final p a() {
        p pVar;
        synchronized (this.a.a) {
            pVar = (p) this.a.d.get();
        }
        if (pVar == null || this.a != pVar.e()) {
            return null;
        }
        return pVar;
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onCommand(String str, Bundle bundle, ResultReceiver resultReceiver) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        MediaSessionCompat.ensureClassLoader(bundle);
        b(pVarA);
        try {
            if (str.equals(MediaControllerCompat.COMMAND_GET_EXTRA_BINDER)) {
                Bundle bundle2 = new Bundle();
                MediaSessionCompat.Token token = pVarA.c;
                IMediaSession extraBinder = token.getExtraBinder();
                bundle2.putBinder(MediaSessionCompat.KEY_EXTRA_BINDER, extraBinder == null ? null : extraBinder.asBinder());
                va2 session2Token = token.getSession2Token();
                if (session2Token == null) {
                    bundle2.putParcelable(MediaSessionCompat.KEY_SESSION2_TOKEN, null);
                } else {
                    Bundle bundle3 = new Bundle();
                    bundle3.putParcelable("a", new ParcelImpl(session2Token));
                    bundle2.putParcelable(MediaSessionCompat.KEY_SESSION2_TOKEN, bundle3);
                }
                resultReceiver.send(0, bundle2);
            } else {
                boolean zEquals = str.equals(MediaControllerCompat.COMMAND_ADD_QUEUE_ITEM);
                MediaSessionCompat.Callback callback = this.a;
                if (zEquals) {
                    callback.onAddQueueItem((MediaDescriptionCompat) bundle.getParcelable(MediaControllerCompat.COMMAND_ARGUMENT_MEDIA_DESCRIPTION));
                } else if (str.equals(MediaControllerCompat.COMMAND_ADD_QUEUE_ITEM_AT)) {
                    callback.onAddQueueItem((MediaDescriptionCompat) bundle.getParcelable(MediaControllerCompat.COMMAND_ARGUMENT_MEDIA_DESCRIPTION), bundle.getInt(MediaControllerCompat.COMMAND_ARGUMENT_INDEX));
                } else if (str.equals(MediaControllerCompat.COMMAND_REMOVE_QUEUE_ITEM)) {
                    callback.onRemoveQueueItem((MediaDescriptionCompat) bundle.getParcelable(MediaControllerCompat.COMMAND_ARGUMENT_MEDIA_DESCRIPTION));
                } else if (!str.equals(MediaControllerCompat.COMMAND_REMOVE_QUEUE_ITEM_AT)) {
                    callback.onCommand(str, bundle, resultReceiver);
                } else if (pVarA.h != null) {
                    int i = bundle.getInt(MediaControllerCompat.COMMAND_ARGUMENT_INDEX, -1);
                    MediaSessionCompat.QueueItem queueItem = (i < 0 || i >= pVarA.h.size()) ? null : (MediaSessionCompat.QueueItem) pVarA.h.get(i);
                    if (queueItem != null) {
                        callback.onRemoveQueueItem(queueItem.getDescription());
                    }
                }
            }
        } catch (BadParcelableException unused) {
            Log.e("MediaSessionCompat", "Could not unparcel the extra data.");
        }
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onCustomAction(String str, Bundle bundle) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        MediaSessionCompat.ensureClassLoader(bundle);
        b(pVarA);
        try {
            boolean zEquals = str.equals(MediaSessionCompat.ACTION_PLAY_FROM_URI);
            MediaSessionCompat.Callback callback = this.a;
            if (zEquals) {
                Uri uri = (Uri) bundle.getParcelable(MediaSessionCompat.ACTION_ARGUMENT_URI);
                Bundle bundle2 = bundle.getBundle(MediaSessionCompat.ACTION_ARGUMENT_EXTRAS);
                MediaSessionCompat.ensureClassLoader(bundle2);
                callback.onPlayFromUri(uri, bundle2);
            } else if (str.equals(MediaSessionCompat.ACTION_PREPARE)) {
                callback.onPrepare();
            } else if (str.equals(MediaSessionCompat.ACTION_PREPARE_FROM_MEDIA_ID)) {
                String string = bundle.getString(MediaSessionCompat.ACTION_ARGUMENT_MEDIA_ID);
                Bundle bundle3 = bundle.getBundle(MediaSessionCompat.ACTION_ARGUMENT_EXTRAS);
                MediaSessionCompat.ensureClassLoader(bundle3);
                callback.onPrepareFromMediaId(string, bundle3);
            } else if (str.equals(MediaSessionCompat.ACTION_PREPARE_FROM_SEARCH)) {
                String string2 = bundle.getString(MediaSessionCompat.ACTION_ARGUMENT_QUERY);
                Bundle bundle4 = bundle.getBundle(MediaSessionCompat.ACTION_ARGUMENT_EXTRAS);
                MediaSessionCompat.ensureClassLoader(bundle4);
                callback.onPrepareFromSearch(string2, bundle4);
            } else if (str.equals(MediaSessionCompat.ACTION_PREPARE_FROM_URI)) {
                Uri uri2 = (Uri) bundle.getParcelable(MediaSessionCompat.ACTION_ARGUMENT_URI);
                Bundle bundle5 = bundle.getBundle(MediaSessionCompat.ACTION_ARGUMENT_EXTRAS);
                MediaSessionCompat.ensureClassLoader(bundle5);
                callback.onPrepareFromUri(uri2, bundle5);
            } else if (str.equals(MediaSessionCompat.ACTION_SET_CAPTIONING_ENABLED)) {
                callback.onSetCaptioningEnabled(bundle.getBoolean(MediaSessionCompat.ACTION_ARGUMENT_CAPTIONING_ENABLED));
            } else if (str.equals(MediaSessionCompat.ACTION_SET_REPEAT_MODE)) {
                callback.onSetRepeatMode(bundle.getInt(MediaSessionCompat.ACTION_ARGUMENT_REPEAT_MODE));
            } else if (str.equals(MediaSessionCompat.ACTION_SET_SHUFFLE_MODE)) {
                callback.onSetShuffleMode(bundle.getInt(MediaSessionCompat.ACTION_ARGUMENT_SHUFFLE_MODE));
            } else if (str.equals(MediaSessionCompat.ACTION_SET_RATING)) {
                RatingCompat ratingCompat = (RatingCompat) bundle.getParcelable(MediaSessionCompat.ACTION_ARGUMENT_RATING);
                Bundle bundle6 = bundle.getBundle(MediaSessionCompat.ACTION_ARGUMENT_EXTRAS);
                MediaSessionCompat.ensureClassLoader(bundle6);
                callback.onSetRating(ratingCompat, bundle6);
            } else if (str.equals(MediaSessionCompat.ACTION_SET_PLAYBACK_SPEED)) {
                callback.onSetPlaybackSpeed(bundle.getFloat(MediaSessionCompat.ACTION_ARGUMENT_PLAYBACK_SPEED, 1.0f));
            } else {
                callback.onCustomAction(str, bundle);
            }
        } catch (BadParcelableException unused) {
            Log.e("MediaSessionCompat", "Could not unparcel the data.");
        }
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onFastForward() {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onFastForward();
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final boolean onMediaButtonEvent(Intent intent) {
        p pVarA = a();
        if (pVarA == null) {
            return false;
        }
        b(pVarA);
        boolean zOnMediaButtonEvent = this.a.onMediaButtonEvent(intent);
        pVarA.b(null);
        return zOnMediaButtonEvent || super.onMediaButtonEvent(intent);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onPause() {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onPause();
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onPlay() {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onPlay();
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onPlayFromMediaId(String str, Bundle bundle) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        MediaSessionCompat.ensureClassLoader(bundle);
        b(pVarA);
        this.a.onPlayFromMediaId(str, bundle);
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onPlayFromSearch(String str, Bundle bundle) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        MediaSessionCompat.ensureClassLoader(bundle);
        b(pVarA);
        this.a.onPlayFromSearch(str, bundle);
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onPlayFromUri(Uri uri, Bundle bundle) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        MediaSessionCompat.ensureClassLoader(bundle);
        b(pVarA);
        this.a.onPlayFromUri(uri, bundle);
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onPrepare() {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onPrepare();
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onPrepareFromMediaId(String str, Bundle bundle) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        MediaSessionCompat.ensureClassLoader(bundle);
        b(pVarA);
        this.a.onPrepareFromMediaId(str, bundle);
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onPrepareFromSearch(String str, Bundle bundle) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        MediaSessionCompat.ensureClassLoader(bundle);
        b(pVarA);
        this.a.onPrepareFromSearch(str, bundle);
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onPrepareFromUri(Uri uri, Bundle bundle) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        MediaSessionCompat.ensureClassLoader(bundle);
        b(pVarA);
        this.a.onPrepareFromUri(uri, bundle);
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onRewind() {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onRewind();
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onSeekTo(long j) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onSeekTo(j);
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onSetPlaybackSpeed(float f) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onSetPlaybackSpeed(f);
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onSetRating(Rating rating) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onSetRating(RatingCompat.fromRating(rating));
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onSkipToNext() {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onSkipToNext();
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onSkipToPrevious() {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onSkipToPrevious();
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onSkipToQueueItem(long j) {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onSkipToQueueItem(j);
        pVarA.b(null);
    }

    @Override // android.media.session.MediaSession.Callback
    public final void onStop() {
        p pVarA = a();
        if (pVarA == null) {
            return;
        }
        b(pVarA);
        this.a.onStop();
        pVarA.b(null);
    }
}
