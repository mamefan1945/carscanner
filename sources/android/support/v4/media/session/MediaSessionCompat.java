package android.support.v4.media.session;

import android.app.PendingIntent;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.graphics.Bitmap;
import android.media.AudioAttributes;
import android.media.MediaDescription;
import android.media.MediaMetadata;
import android.media.VolumeProvider;
import android.media.session.MediaSession;
import android.net.Uri;
import android.os.BadParcelableException;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.os.Parcel;
import android.os.Parcelable;
import android.os.ResultReceiver;
import android.support.v4.media.MediaDescriptionCompat;
import android.support.v4.media.MediaMetadataCompat;
import android.support.v4.media.RatingCompat;
import android.text.TextUtils;
import android.util.Log;
import android.view.KeyEvent;
import android.view.ViewConfiguration;
import androidx.media.MediaSessionManager;
import androidx.media.VolumeProviderCompat;
import androidx.media.session.MediaButtonReceiver;
import androidx.versionedparcelable.ParcelImpl;
import defpackage.ca1;
import defpackage.jj1;
import defpackage.py0;
import defpackage.qy0;
import defpackage.ry0;
import defpackage.sy0;
import defpackage.va2;
import java.lang.ref.WeakReference;
import java.lang.reflect.Field;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public class MediaSessionCompat {
    public static final String ACTION_ARGUMENT_CAPTIONING_ENABLED = "android.support.v4.media.session.action.ARGUMENT_CAPTIONING_ENABLED";
    public static final String ACTION_ARGUMENT_EXTRAS = "android.support.v4.media.session.action.ARGUMENT_EXTRAS";
    public static final String ACTION_ARGUMENT_MEDIA_ID = "android.support.v4.media.session.action.ARGUMENT_MEDIA_ID";
    public static final String ACTION_ARGUMENT_PLAYBACK_SPEED = "android.support.v4.media.session.action.ARGUMENT_PLAYBACK_SPEED";
    public static final String ACTION_ARGUMENT_QUERY = "android.support.v4.media.session.action.ARGUMENT_QUERY";
    public static final String ACTION_ARGUMENT_RATING = "android.support.v4.media.session.action.ARGUMENT_RATING";
    public static final String ACTION_ARGUMENT_REPEAT_MODE = "android.support.v4.media.session.action.ARGUMENT_REPEAT_MODE";
    public static final String ACTION_ARGUMENT_SHUFFLE_MODE = "android.support.v4.media.session.action.ARGUMENT_SHUFFLE_MODE";
    public static final String ACTION_ARGUMENT_URI = "android.support.v4.media.session.action.ARGUMENT_URI";
    public static final String ACTION_FLAG_AS_INAPPROPRIATE = "android.support.v4.media.session.action.FLAG_AS_INAPPROPRIATE";
    public static final String ACTION_FOLLOW = "android.support.v4.media.session.action.FOLLOW";
    public static final String ACTION_PLAY_FROM_URI = "android.support.v4.media.session.action.PLAY_FROM_URI";
    public static final String ACTION_PREPARE = "android.support.v4.media.session.action.PREPARE";
    public static final String ACTION_PREPARE_FROM_MEDIA_ID = "android.support.v4.media.session.action.PREPARE_FROM_MEDIA_ID";
    public static final String ACTION_PREPARE_FROM_SEARCH = "android.support.v4.media.session.action.PREPARE_FROM_SEARCH";
    public static final String ACTION_PREPARE_FROM_URI = "android.support.v4.media.session.action.PREPARE_FROM_URI";
    public static final String ACTION_SET_CAPTIONING_ENABLED = "android.support.v4.media.session.action.SET_CAPTIONING_ENABLED";
    public static final String ACTION_SET_PLAYBACK_SPEED = "android.support.v4.media.session.action.SET_PLAYBACK_SPEED";
    public static final String ACTION_SET_RATING = "android.support.v4.media.session.action.SET_RATING";
    public static final String ACTION_SET_REPEAT_MODE = "android.support.v4.media.session.action.SET_REPEAT_MODE";
    public static final String ACTION_SET_SHUFFLE_MODE = "android.support.v4.media.session.action.SET_SHUFFLE_MODE";
    public static final String ACTION_SKIP_AD = "android.support.v4.media.session.action.SKIP_AD";
    public static final String ACTION_UNFOLLOW = "android.support.v4.media.session.action.UNFOLLOW";
    public static final String ARGUMENT_MEDIA_ATTRIBUTE = "android.support.v4.media.session.ARGUMENT_MEDIA_ATTRIBUTE";
    public static final String ARGUMENT_MEDIA_ATTRIBUTE_VALUE = "android.support.v4.media.session.ARGUMENT_MEDIA_ATTRIBUTE_VALUE";

    @Deprecated
    public static final int FLAG_HANDLES_MEDIA_BUTTONS = 1;
    public static final int FLAG_HANDLES_QUEUE_COMMANDS = 4;

    @Deprecated
    public static final int FLAG_HANDLES_TRANSPORT_CONTROLS = 2;
    public static final String KEY_EXTRA_BINDER = "android.support.v4.media.session.EXTRA_BINDER";
    public static final String KEY_SESSION2_TOKEN = "android.support.v4.media.session.SESSION_TOKEN2";
    public static final String KEY_TOKEN = "android.support.v4.media.session.TOKEN";
    public static final int MEDIA_ATTRIBUTE_ALBUM = 1;
    public static final int MEDIA_ATTRIBUTE_ARTIST = 0;
    public static final int MEDIA_ATTRIBUTE_PLAYLIST = 2;
    public final n a;
    public final MediaControllerCompat b;
    public final ArrayList c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static abstract class Callback {
        public boolean c;
        public l e;
        public final Object a = new Object();
        public final m b = new m(this);
        public WeakReference d = new WeakReference(null);

        public final void a(n nVar, Handler handler) {
            if (this.c) {
                this.c = false;
                handler.removeMessages(1);
                PlaybackStateCompat playbackStateCompat = ((p) nVar).g;
                long actions = playbackStateCompat == null ? 0L : playbackStateCompat.getActions();
                boolean z = playbackStateCompat != null && playbackStateCompat.getState() == 3;
                boolean z2 = (516 & actions) != 0;
                boolean z3 = (actions & 514) != 0;
                if (z && z3) {
                    onPause();
                } else {
                    if (z || !z2) {
                        return;
                    }
                    onPlay();
                }
            }
        }

        public final void b(p pVar, Handler handler) {
            synchronized (this.a) {
                try {
                    this.d = new WeakReference(pVar);
                    l lVar = this.e;
                    l lVar2 = null;
                    if (lVar != null) {
                        lVar.removeCallbacksAndMessages(null);
                    }
                    if (handler != null) {
                        lVar2 = new l(this, handler.getLooper());
                    }
                    this.e = lVar2;
                } catch (Throwable th) {
                    throw th;
                }
            }
        }

        public boolean onMediaButtonEvent(Intent intent) {
            n nVar;
            l lVar;
            KeyEvent keyEvent;
            if (Build.VERSION.SDK_INT < 27) {
                synchronized (this.a) {
                    nVar = (n) this.d.get();
                    lVar = this.e;
                }
                if (nVar != null && lVar != null && (keyEvent = (KeyEvent) intent.getParcelableExtra("android.intent.extra.KEY_EVENT")) != null && keyEvent.getAction() == 0) {
                    MediaSessionManager.RemoteUserInfo remoteUserInfoC = nVar.c();
                    int keyCode = keyEvent.getKeyCode();
                    if (keyCode != 79 && keyCode != 85) {
                        a(nVar, lVar);
                        return false;
                    }
                    if (keyEvent.getRepeatCount() != 0) {
                        a(nVar, lVar);
                        return true;
                    }
                    if (!this.c) {
                        this.c = true;
                        lVar.sendMessageDelayed(lVar.obtainMessage(1, remoteUserInfoC), ViewConfiguration.getDoubleTapTimeout());
                        return true;
                    }
                    lVar.removeMessages(1);
                    this.c = false;
                    PlaybackStateCompat playbackStateCompat = ((p) nVar).g;
                    if (((playbackStateCompat == null ? 0L : playbackStateCompat.getActions()) & 32) != 0) {
                        onSkipToNext();
                    }
                    return true;
                }
            }
            return false;
        }

        public void onAddQueueItem(MediaDescriptionCompat mediaDescriptionCompat, int i) {
        }

        public void onSetRating(RatingCompat ratingCompat, Bundle bundle) {
        }

        public void onFastForward() {
        }

        public void onPause() {
        }

        public void onPlay() {
        }

        public void onPrepare() {
        }

        public void onRewind() {
        }

        public void onSkipToNext() {
        }

        public void onSkipToPrevious() {
        }

        public void onStop() {
        }

        public void onAddQueueItem(MediaDescriptionCompat mediaDescriptionCompat) {
        }

        public void onRemoveQueueItem(MediaDescriptionCompat mediaDescriptionCompat) {
        }

        @Deprecated
        public void onRemoveQueueItemAt(int i) {
        }

        public void onSeekTo(long j) {
        }

        public void onSetCaptioningEnabled(boolean z) {
        }

        public void onSetPlaybackSpeed(float f) {
        }

        public void onSetRating(RatingCompat ratingCompat) {
        }

        public void onSetRepeatMode(int i) {
        }

        public void onSetShuffleMode(int i) {
        }

        public void onSkipToQueueItem(long j) {
        }

        public void onCustomAction(String str, Bundle bundle) {
        }

        public void onPlayFromMediaId(String str, Bundle bundle) {
        }

        public void onPlayFromSearch(String str, Bundle bundle) {
        }

        public void onPlayFromUri(Uri uri, Bundle bundle) {
        }

        public void onPrepareFromMediaId(String str, Bundle bundle) {
        }

        public void onPrepareFromSearch(String str, Bundle bundle) {
        }

        public void onPrepareFromUri(Uri uri, Bundle bundle) {
        }

        public void onCommand(String str, Bundle bundle, ResultReceiver resultReceiver) {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public interface OnActiveChangeListener {
        void a();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface RegistrationCallback {
        void a();

        void b();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ResultReceiverWrapper implements Parcelable {
        public static final Parcelable.Creator<ResultReceiverWrapper> CREATOR = new s();
        public ResultReceiver a;

        @Override // android.os.Parcelable
        public final int describeContents() {
            return 0;
        }

        @Override // android.os.Parcelable
        public final void writeToParcel(Parcel parcel, int i) {
            this.a.writeToParcel(parcel, i);
        }
    }

    public MediaSessionCompat(Context context, String str, ComponentName componentName, PendingIntent pendingIntent, Bundle bundle, va2 va2Var) {
        p qy0Var;
        this.c = new ArrayList();
        if (context == null) {
            jj1.h("context must not be null");
            throw null;
        }
        if (TextUtils.isEmpty(str)) {
            jj1.h("tag must not be null or empty");
            throw null;
        }
        if (componentName == null && (componentName = MediaButtonReceiver.getMediaButtonReceiverComponent(context)) == null) {
            Log.w("MediaSessionCompat", "Couldn't find a unique registered media button receiver in the given context.");
        }
        if (componentName != null && pendingIntent == null) {
            Intent intent = new Intent("android.intent.action.MEDIA_BUTTON");
            intent.setComponent(componentName);
            pendingIntent = PendingIntent.getBroadcast(context, 0, intent, Build.VERSION.SDK_INT >= 31 ? 33554432 : 0);
        }
        int i = Build.VERSION.SDK_INT;
        if (i >= 29) {
            qy0Var = new sy0(context, str, va2Var, bundle);
            this.a = qy0Var;
        } else if (i >= 28) {
            qy0Var = new ry0(context, str, va2Var, bundle);
            this.a = qy0Var;
        } else {
            qy0Var = new qy0(context, str, va2Var, bundle);
            this.a = qy0Var;
        }
        setCallback(new k(), new Handler(Looper.myLooper() != null ? Looper.myLooper() : Looper.getMainLooper()));
        qy0Var.a.setMediaButtonReceiver(pendingIntent);
        this.b = new MediaControllerCompat(context, this);
    }

    public static void ensureClassLoader(Bundle bundle) {
        if (bundle != null) {
            bundle.setClassLoader(MediaSessionCompat.class.getClassLoader());
        }
    }

    public static MediaSessionCompat fromMediaSession(Context context, Object obj) {
        p ry0Var;
        if (context == null || obj == null) {
            return null;
        }
        int i = Build.VERSION.SDK_INT;
        if (i >= 29) {
            ry0Var = new sy0(obj);
            ry0Var.e = ((MediaSession) obj).getController().getSessionInfo();
        } else {
            ry0Var = i >= 28 ? new ry0(obj) : new p(obj);
        }
        return new MediaSessionCompat(context, ry0Var);
    }

    public static int getBitmapDimensionLimit() {
        return py0.a;
    }

    public static Bitmap getScaledBitmap(Bitmap bitmap, int i) {
        int iMin = Math.min(getBitmapDimensionLimit(), i);
        int width = bitmap.getWidth();
        int height = bitmap.getHeight();
        if (width > iMin || height > iMin) {
            float f = iMin;
            float f2 = width;
            float f3 = height;
            float fMin = Math.min(f / f2, f / f3);
            bitmap = Bitmap.createScaledBitmap(bitmap, (int) (f2 * fMin), (int) (f3 * fMin), true);
        }
        return Build.VERSION.SDK_INT >= 31 ? bitmap.asShared() : bitmap;
    }

    public static Bundle unparcelWithClassLoader(Bundle bundle) {
        if (bundle == null) {
            return null;
        }
        ensureClassLoader(bundle);
        try {
            bundle.isEmpty();
            return bundle;
        } catch (BadParcelableException unused) {
            Log.e("MediaSessionCompat", "Could not unparcel the data.");
            return null;
        }
    }

    public void addOnActiveChangeListener(OnActiveChangeListener onActiveChangeListener) {
        if (onActiveChangeListener != null) {
            this.c.add(onActiveChangeListener);
        } else {
            jj1.h("Listener may not be null");
        }
    }

    public String getCallingPackage() {
        return ((p) this.a).f();
    }

    public MediaControllerCompat getController() {
        return this.b;
    }

    public final MediaSessionManager.RemoteUserInfo getCurrentControllerInfo() {
        return this.a.c();
    }

    public Object getMediaSession() {
        return ((p) this.a).a;
    }

    public Object getRemoteControlClient() {
        this.a.getClass();
        return null;
    }

    public Token getSessionToken() {
        return ((p) this.a).c;
    }

    public boolean isActive() {
        return ((p) this.a).a.isActive();
    }

    public void release() {
        p pVar = (p) this.a;
        MediaSession mediaSession = pVar.a;
        pVar.f.kill();
        if (Build.VERSION.SDK_INT == 27) {
            try {
                Field declaredField = mediaSession.getClass().getDeclaredField("mCallback");
                declaredField.setAccessible(true);
                Handler handler = (Handler) declaredField.get(mediaSession);
                if (handler != null) {
                    handler.removeCallbacksAndMessages(null);
                }
            } catch (Exception e) {
                Log.w("MediaSessionCompat", "Exception happened while accessing MediaSession.mCallback.", e);
            }
        }
        mediaSession.setCallback(null);
        pVar.b.a.set(null);
        mediaSession.release();
    }

    public void removeOnActiveChangeListener(OnActiveChangeListener onActiveChangeListener) {
        if (onActiveChangeListener != null) {
            this.c.remove(onActiveChangeListener);
        } else {
            jj1.h("Listener may not be null");
        }
    }

    public void sendSessionEvent(String str, Bundle bundle) {
        if (TextUtils.isEmpty(str)) {
            jj1.h("event cannot be null or empty");
        } else {
            ((p) this.a).a.sendSessionEvent(str, bundle);
        }
    }

    public void setActive(boolean z) {
        ((p) this.a).a.setActive(z);
        ArrayList arrayList = this.c;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            ((OnActiveChangeListener) obj).a();
        }
    }

    public void setCallback(Callback callback, Handler handler) {
        n nVar = this.a;
        if (callback == null) {
            ((p) nVar).g(null, null);
            return;
        }
        if (handler == null) {
            handler = new Handler();
        }
        ((p) nVar).g(callback, handler);
    }

    /*  JADX ERROR: NullPointerException in pass: BlockProcessor
        java.lang.NullPointerException: Cannot invoke "jadx.core.dex.nodes.BlockNode.getPredecessors()" because "to" is null
        	at jadx.core.dex.visitors.blocks.BlockSplitter.connect(BlockSplitter.java:159)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.connectSplittersAndHandlers(BlockExceptionHandler.java:501)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.wrapBlocksWithTryCatch(BlockExceptionHandler.java:382)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.connectExcHandlers(BlockExceptionHandler.java:91)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.process(BlockExceptionHandler.java:62)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.independentBlockTreeMod(BlockProcessor.java:422)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.processBlocksTree(BlockProcessor.java:57)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.visit(BlockProcessor.java:50)
        */
    public void setCaptioningEnabled(boolean r4) {
        /*
            r3 = this;
            android.support.v4.media.session.n r3 = r3.a
            android.support.v4.media.session.p r3 = (android.support.v4.media.session.p) r3
            boolean r0 = r3.k
            if (r0 == r4) goto L2f
            r3.k = r4
            java.lang.Object r0 = r3.d
            monitor-enter(r0)
            android.os.RemoteCallbackList r1 = r3.f     // Catch: java.lang.Throwable -> L23
            int r1 = r1.beginBroadcast()     // Catch: java.lang.Throwable -> L23
            int r1 = r1 + (-1)
        L15:
            android.os.RemoteCallbackList r2 = r3.f
            if (r1 < 0) goto L28
            android.os.IInterface r2 = r2.getBroadcastItem(r1)     // Catch: java.lang.Throwable -> L23
            android.support.v4.media.session.IMediaControllerCallback r2 = (android.support.v4.media.session.IMediaControllerCallback) r2     // Catch: java.lang.Throwable -> L23
            r2.onCaptioningEnabledChanged(r4)     // Catch: java.lang.Throwable -> L23 android.os.RemoteException -> L25
            goto L25
        L23:
            r3 = move-exception
            goto L2d
        L25:
            int r1 = r1 + (-1)
            goto L15
        L28:
            r2.finishBroadcast()     // Catch: java.lang.Throwable -> L23
            monitor-exit(r0)     // Catch: java.lang.Throwable -> L23
            goto L2f
        L2d:
            monitor-exit(r0)     // Catch: java.lang.Throwable -> L23
            throw r3
        L2f:
            return
        */
        throw new UnsupportedOperationException("Method not decompiled: android.support.v4.media.session.MediaSessionCompat.setCaptioningEnabled(boolean):void");
    }

    public void setExtras(Bundle bundle) {
        ((p) this.a).a.setExtras(bundle);
    }

    public void setFlags(int i) {
        ((p) this.a).a.setFlags(i | 3);
    }

    public void setMediaButtonReceiver(PendingIntent pendingIntent) {
        ((p) this.a).a.setMediaButtonReceiver(pendingIntent);
    }

    public void setMetadata(MediaMetadataCompat mediaMetadataCompat) {
        p pVar = (p) this.a;
        pVar.i = mediaMetadataCompat;
        pVar.a.setMetadata(mediaMetadataCompat == null ? null : (MediaMetadata) mediaMetadataCompat.getMediaMetadata());
    }

    /*  JADX ERROR: NullPointerException in pass: BlockProcessor
        java.lang.NullPointerException: Cannot invoke "jadx.core.dex.nodes.BlockNode.getPredecessors()" because "to" is null
        	at jadx.core.dex.visitors.blocks.BlockSplitter.connect(BlockSplitter.java:159)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.connectSplittersAndHandlers(BlockExceptionHandler.java:501)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.wrapBlocksWithTryCatch(BlockExceptionHandler.java:382)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.connectExcHandlers(BlockExceptionHandler.java:91)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.process(BlockExceptionHandler.java:62)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.independentBlockTreeMod(BlockProcessor.java:422)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.processBlocksTree(BlockProcessor.java:57)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.visit(BlockProcessor.java:50)
        */
    public void setPlaybackState(android.support.v4.media.session.PlaybackStateCompat r4) {
        /*
            r3 = this;
            android.support.v4.media.session.n r3 = r3.a
            android.support.v4.media.session.p r3 = (android.support.v4.media.session.p) r3
            r3.g = r4
            java.lang.Object r0 = r3.d
            monitor-enter(r0)
            android.os.RemoteCallbackList r1 = r3.f     // Catch: java.lang.Throwable -> L1f
            int r1 = r1.beginBroadcast()     // Catch: java.lang.Throwable -> L1f
            int r1 = r1 + (-1)
        L11:
            android.os.RemoteCallbackList r2 = r3.f
            if (r1 < 0) goto L24
            android.os.IInterface r2 = r2.getBroadcastItem(r1)     // Catch: java.lang.Throwable -> L1f
            android.support.v4.media.session.IMediaControllerCallback r2 = (android.support.v4.media.session.IMediaControllerCallback) r2     // Catch: java.lang.Throwable -> L1f
            r2.onPlaybackStateChanged(r4)     // Catch: java.lang.Throwable -> L1f android.os.RemoteException -> L21
            goto L21
        L1f:
            r3 = move-exception
            goto L38
        L21:
            int r1 = r1 + (-1)
            goto L11
        L24:
            r2.finishBroadcast()     // Catch: java.lang.Throwable -> L1f
            monitor-exit(r0)     // Catch: java.lang.Throwable -> L1f
            android.media.session.MediaSession r3 = r3.a
            if (r4 != 0) goto L2e
            r4 = 0
            goto L34
        L2e:
            java.lang.Object r4 = r4.getPlaybackState()
            android.media.session.PlaybackState r4 = (android.media.session.PlaybackState) r4
        L34:
            r3.setPlaybackState(r4)
            return
        L38:
            monitor-exit(r0)     // Catch: java.lang.Throwable -> L1f
            throw r3
        */
        throw new UnsupportedOperationException("Method not decompiled: android.support.v4.media.session.MediaSessionCompat.setPlaybackState(android.support.v4.media.session.PlaybackStateCompat):void");
    }

    public void setPlaybackToLocal(int i) {
        p pVar = (p) this.a;
        pVar.getClass();
        AudioAttributes.Builder builder = new AudioAttributes.Builder();
        builder.setLegacyStreamType(i);
        pVar.a.setPlaybackToLocal(builder.build());
    }

    public void setPlaybackToRemote(VolumeProviderCompat volumeProviderCompat) {
        if (volumeProviderCompat != null) {
            ((p) this.a).a.setPlaybackToRemote((VolumeProvider) volumeProviderCompat.getVolumeProvider());
        } else {
            jj1.h("volumeProvider may not be null!");
        }
    }

    public void setQueue(List<QueueItem> list) {
        if (list != null) {
            HashSet hashSet = new HashSet();
            for (QueueItem queueItem : list) {
                if (queueItem == null) {
                    jj1.h("queue shouldn't have null items");
                    return;
                }
                if (hashSet.contains(Long.valueOf(queueItem.getQueueId()))) {
                    Log.e("MediaSessionCompat", "Found duplicate queue id: " + queueItem.getQueueId(), new IllegalArgumentException("id of each queue item should be unique"));
                }
                hashSet.add(Long.valueOf(queueItem.getQueueId()));
            }
        }
        p pVar = (p) this.a;
        MediaSession mediaSession = pVar.a;
        pVar.h = list;
        if (list == null) {
            mediaSession.setQueue(null);
            return;
        }
        ArrayList arrayList = new ArrayList(list.size());
        Iterator<QueueItem> it = list.iterator();
        while (it.hasNext()) {
            arrayList.add((MediaSession.QueueItem) it.next().getQueueItem());
        }
        mediaSession.setQueue(arrayList);
    }

    public void setQueueTitle(CharSequence charSequence) {
        ((p) this.a).a.setQueueTitle(charSequence);
    }

    public void setRatingType(int i) {
        this.a.a(i);
    }

    public void setRegistrationCallback(RegistrationCallback registrationCallback, Handler handler) {
        p pVar = (p) this.a;
        synchronized (pVar.d) {
            try {
                r rVar = pVar.o;
                if (rVar != null) {
                    rVar.removeCallbacksAndMessages(null);
                }
                if (registrationCallback != null) {
                    pVar.o = new r(handler.getLooper(), registrationCallback);
                } else {
                    pVar.o = null;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    /*  JADX ERROR: NullPointerException in pass: BlockProcessor
        java.lang.NullPointerException: Cannot invoke "jadx.core.dex.nodes.BlockNode.getPredecessors()" because "to" is null
        	at jadx.core.dex.visitors.blocks.BlockSplitter.connect(BlockSplitter.java:159)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.connectSplittersAndHandlers(BlockExceptionHandler.java:501)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.wrapBlocksWithTryCatch(BlockExceptionHandler.java:382)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.connectExcHandlers(BlockExceptionHandler.java:91)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.process(BlockExceptionHandler.java:62)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.independentBlockTreeMod(BlockProcessor.java:422)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.processBlocksTree(BlockProcessor.java:57)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.visit(BlockProcessor.java:50)
        */
    public void setRepeatMode(int r4) {
        /*
            r3 = this;
            android.support.v4.media.session.n r3 = r3.a
            android.support.v4.media.session.p r3 = (android.support.v4.media.session.p) r3
            int r0 = r3.l
            if (r0 == r4) goto L2f
            r3.l = r4
            java.lang.Object r0 = r3.d
            monitor-enter(r0)
            android.os.RemoteCallbackList r1 = r3.f     // Catch: java.lang.Throwable -> L23
            int r1 = r1.beginBroadcast()     // Catch: java.lang.Throwable -> L23
            int r1 = r1 + (-1)
        L15:
            android.os.RemoteCallbackList r2 = r3.f
            if (r1 < 0) goto L28
            android.os.IInterface r2 = r2.getBroadcastItem(r1)     // Catch: java.lang.Throwable -> L23
            android.support.v4.media.session.IMediaControllerCallback r2 = (android.support.v4.media.session.IMediaControllerCallback) r2     // Catch: java.lang.Throwable -> L23
            r2.onRepeatModeChanged(r4)     // Catch: java.lang.Throwable -> L23 android.os.RemoteException -> L25
            goto L25
        L23:
            r3 = move-exception
            goto L2d
        L25:
            int r1 = r1 + (-1)
            goto L15
        L28:
            r2.finishBroadcast()     // Catch: java.lang.Throwable -> L23
            monitor-exit(r0)     // Catch: java.lang.Throwable -> L23
            goto L2f
        L2d:
            monitor-exit(r0)     // Catch: java.lang.Throwable -> L23
            throw r3
        L2f:
            return
        */
        throw new UnsupportedOperationException("Method not decompiled: android.support.v4.media.session.MediaSessionCompat.setRepeatMode(int):void");
    }

    public void setSessionActivity(PendingIntent pendingIntent) {
        ((p) this.a).a.setSessionActivity(pendingIntent);
    }

    /*  JADX ERROR: NullPointerException in pass: BlockProcessor
        java.lang.NullPointerException: Cannot invoke "jadx.core.dex.nodes.BlockNode.getPredecessors()" because "to" is null
        	at jadx.core.dex.visitors.blocks.BlockSplitter.connect(BlockSplitter.java:159)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.connectSplittersAndHandlers(BlockExceptionHandler.java:501)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.wrapBlocksWithTryCatch(BlockExceptionHandler.java:382)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.connectExcHandlers(BlockExceptionHandler.java:91)
        	at jadx.core.dex.visitors.blocks.BlockExceptionHandler.process(BlockExceptionHandler.java:62)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.independentBlockTreeMod(BlockProcessor.java:422)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.processBlocksTree(BlockProcessor.java:57)
        	at jadx.core.dex.visitors.blocks.BlockProcessor.visit(BlockProcessor.java:50)
        */
    public void setShuffleMode(int r4) {
        /*
            r3 = this;
            android.support.v4.media.session.n r3 = r3.a
            android.support.v4.media.session.p r3 = (android.support.v4.media.session.p) r3
            int r0 = r3.m
            if (r0 == r4) goto L2f
            r3.m = r4
            java.lang.Object r0 = r3.d
            monitor-enter(r0)
            android.os.RemoteCallbackList r1 = r3.f     // Catch: java.lang.Throwable -> L23
            int r1 = r1.beginBroadcast()     // Catch: java.lang.Throwable -> L23
            int r1 = r1 + (-1)
        L15:
            android.os.RemoteCallbackList r2 = r3.f
            if (r1 < 0) goto L28
            android.os.IInterface r2 = r2.getBroadcastItem(r1)     // Catch: java.lang.Throwable -> L23
            android.support.v4.media.session.IMediaControllerCallback r2 = (android.support.v4.media.session.IMediaControllerCallback) r2     // Catch: java.lang.Throwable -> L23
            r2.onShuffleModeChanged(r4)     // Catch: java.lang.Throwable -> L23 android.os.RemoteException -> L25
            goto L25
        L23:
            r3 = move-exception
            goto L2d
        L25:
            int r1 = r1 + (-1)
            goto L15
        L28:
            r2.finishBroadcast()     // Catch: java.lang.Throwable -> L23
            monitor-exit(r0)     // Catch: java.lang.Throwable -> L23
            goto L2f
        L2d:
            monitor-exit(r0)     // Catch: java.lang.Throwable -> L23
            throw r3
        L2f:
            return
        */
        throw new UnsupportedOperationException("Method not decompiled: android.support.v4.media.session.MediaSessionCompat.setShuffleMode(int):void");
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class Token implements Parcelable {
        public static final Parcelable.Creator<Token> CREATOR = new t();
        public final Object a = new Object();
        public final Object b;
        public IMediaSession c;
        public va2 d;

        public Token(Object obj, IMediaSession iMediaSession, va2 va2Var) {
            this.b = obj;
            this.c = iMediaSession;
            this.d = va2Var;
        }

        public static Token fromBundle(Bundle bundle) {
            if (bundle == null) {
                return null;
            }
            bundle.setClassLoader(Token.class.getClassLoader());
            IMediaSession iMediaSessionAsInterface = IMediaSession.Stub.asInterface(bundle.getBinder(MediaSessionCompat.KEY_EXTRA_BINDER));
            va2 va2VarA = ca1.a(bundle);
            Token token = (Token) bundle.getParcelable(MediaSessionCompat.KEY_TOKEN);
            if (token == null) {
                return null;
            }
            return new Token(token.b, iMediaSessionAsInterface, va2VarA);
        }

        public static Token fromToken(Object obj, IMediaSession iMediaSession) {
            if (obj != null) {
                if (obj instanceof MediaSession.Token) {
                    return new Token(obj, iMediaSession, null);
                }
                jj1.h("token is not a valid MediaSession.Token object");
            }
            return null;
        }

        @Override // android.os.Parcelable
        public int describeContents() {
            return 0;
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof Token)) {
                return false;
            }
            Object obj2 = ((Token) obj).b;
            Object obj3 = this.b;
            if (obj3 == null) {
                return obj2 == null;
            }
            if (obj2 == null) {
                return false;
            }
            return obj3.equals(obj2);
        }

        public IMediaSession getExtraBinder() {
            IMediaSession iMediaSession;
            synchronized (this.a) {
                iMediaSession = this.c;
            }
            return iMediaSession;
        }

        public va2 getSession2Token() {
            va2 va2Var;
            synchronized (this.a) {
                va2Var = this.d;
            }
            return va2Var;
        }

        public Object getToken() {
            return this.b;
        }

        public final int hashCode() {
            Object obj = this.b;
            if (obj == null) {
                return 0;
            }
            return obj.hashCode();
        }

        public void setExtraBinder(IMediaSession iMediaSession) {
            synchronized (this.a) {
                this.c = iMediaSession;
            }
        }

        public void setSession2Token(va2 va2Var) {
            synchronized (this.a) {
                this.d = va2Var;
            }
        }

        public Bundle toBundle() {
            Bundle bundle = new Bundle();
            bundle.putParcelable(MediaSessionCompat.KEY_TOKEN, this);
            synchronized (this.a) {
                try {
                    IMediaSession iMediaSession = this.c;
                    if (iMediaSession != null) {
                        bundle.putBinder(MediaSessionCompat.KEY_EXTRA_BINDER, iMediaSession.asBinder());
                    }
                    va2 va2Var = this.d;
                    if (va2Var != null) {
                        Bundle bundle2 = new Bundle();
                        bundle2.putParcelable("a", new ParcelImpl(va2Var));
                        bundle.putParcelable(MediaSessionCompat.KEY_SESSION2_TOKEN, bundle2);
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
            return bundle;
        }

        @Override // android.os.Parcelable
        public void writeToParcel(Parcel parcel, int i) {
            parcel.writeParcelable((Parcelable) this.b, i);
        }

        public static Token fromToken(Object obj) {
            return fromToken(obj, null);
        }
    }

    public void setCallback(Callback callback) {
        setCallback(callback, null);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class QueueItem implements Parcelable {
        public static final Parcelable.Creator<QueueItem> CREATOR = new q();
        public static final int UNKNOWN_ID = -1;
        public final MediaDescriptionCompat a;
        public final long b;
        public MediaSession.QueueItem c;

        private QueueItem(MediaSession.QueueItem queueItem, MediaDescriptionCompat mediaDescriptionCompat, long j) {
            if (mediaDescriptionCompat == null) {
                jj1.h("Description cannot be null");
                throw null;
            }
            if (j == -1) {
                jj1.h("Id cannot be QueueItem.UNKNOWN_ID");
                throw null;
            }
            this.a = mediaDescriptionCompat;
            this.b = j;
            this.c = queueItem;
        }

        public static QueueItem fromQueueItem(Object obj) {
            if (obj == null) {
                return null;
            }
            MediaSession.QueueItem queueItem = (MediaSession.QueueItem) obj;
            return new QueueItem(queueItem, MediaDescriptionCompat.fromMediaDescription(queueItem.getDescription()), queueItem.getQueueId());
        }

        public static List<QueueItem> fromQueueItemList(List<?> list) {
            if (list == null) {
                return null;
            }
            ArrayList arrayList = new ArrayList(list.size());
            Iterator<?> it = list.iterator();
            while (it.hasNext()) {
                arrayList.add(fromQueueItem(it.next()));
            }
            return arrayList;
        }

        @Override // android.os.Parcelable
        public int describeContents() {
            return 0;
        }

        public MediaDescriptionCompat getDescription() {
            return this.a;
        }

        public long getQueueId() {
            return this.b;
        }

        public Object getQueueItem() {
            MediaSession.QueueItem queueItem = this.c;
            if (queueItem != null) {
                return queueItem;
            }
            MediaSession.QueueItem queueItem2 = new MediaSession.QueueItem((MediaDescription) this.a.getMediaDescription(), this.b);
            this.c = queueItem2;
            return queueItem2;
        }

        public final String toString() {
            return "MediaSession.QueueItem {Description=" + this.a + ", Id=" + this.b + " }";
        }

        @Override // android.os.Parcelable
        public void writeToParcel(Parcel parcel, int i) {
            this.a.writeToParcel(parcel, i);
            parcel.writeLong(this.b);
        }

        public QueueItem(MediaDescriptionCompat mediaDescriptionCompat, long j) {
            this(null, mediaDescriptionCompat, j);
        }

        public QueueItem(Parcel parcel) {
            this.a = MediaDescriptionCompat.CREATOR.createFromParcel(parcel);
            this.b = parcel.readLong();
        }
    }

    public static Bitmap getScaledBitmap(Bitmap bitmap) {
        return getScaledBitmap(bitmap, getBitmapDimensionLimit());
    }

    public MediaSessionCompat(Context context, String str, ComponentName componentName, PendingIntent pendingIntent) {
        this(context, str, componentName, pendingIntent, null);
    }

    public MediaSessionCompat(Context context, String str, ComponentName componentName, PendingIntent pendingIntent, Bundle bundle) {
        this(context, str, componentName, pendingIntent, bundle, null);
    }

    public MediaSessionCompat(Context context, String str) {
        this(context, str, null, null);
    }

    private MediaSessionCompat(Context context, n nVar) {
        this.c = new ArrayList();
        this.a = nVar;
        this.b = new MediaControllerCompat(context, this);
    }
}
