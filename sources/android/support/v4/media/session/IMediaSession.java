package android.support.v4.media.session;

import android.app.PendingIntent;
import android.net.Uri;
import android.os.Binder;
import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import android.support.v4.media.MediaDescriptionCompat;
import android.support.v4.media.MediaMetadataCompat;
import android.support.v4.media.RatingCompat;
import android.text.TextUtils;
import android.view.KeyEvent;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface IMediaSession extends IInterface {
    public static final String DESCRIPTOR = "android.support.v4.media.session.IMediaSession";

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class _Parcel {
        public static Object a(Parcel parcel, Parcelable.Creator creator) {
            if (parcel.readInt() != 0) {
                return creator.createFromParcel(parcel);
            }
            return null;
        }

        public static void b(Parcel parcel, Parcelable parcelable) {
            if (parcelable == null) {
                parcel.writeInt(0);
            } else {
                parcel.writeInt(1);
                parcelable.writeToParcel(parcel, 1);
            }
        }
    }

    PlaybackStateCompat getPlaybackState();

    int getRepeatMode();

    Bundle getSessionInfo();

    int getShuffleMode();

    boolean isCaptioningEnabled();

    void registerCallbackListener(IMediaControllerCallback iMediaControllerCallback);

    void unregisterCallbackListener(IMediaControllerCallback iMediaControllerCallback);

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Default implements IMediaSession {
        @Override // android.os.IInterface
        public IBinder asBinder() {
            return null;
        }

        public Bundle getExtras() {
            return null;
        }

        public long getFlags() {
            return 0L;
        }

        public PendingIntent getLaunchPendingIntent() {
            return null;
        }

        public MediaMetadataCompat getMetadata() {
            return null;
        }

        public String getPackageName() {
            return null;
        }

        @Override // android.support.v4.media.session.IMediaSession
        public PlaybackStateCompat getPlaybackState() {
            return null;
        }

        public List<MediaSessionCompat.QueueItem> getQueue() {
            return null;
        }

        public CharSequence getQueueTitle() {
            return null;
        }

        public int getRatingType() {
            return 0;
        }

        @Override // android.support.v4.media.session.IMediaSession
        public int getRepeatMode() {
            return 0;
        }

        @Override // android.support.v4.media.session.IMediaSession
        public Bundle getSessionInfo() {
            return null;
        }

        @Override // android.support.v4.media.session.IMediaSession
        public int getShuffleMode() {
            return 0;
        }

        public String getTag() {
            return null;
        }

        public ParcelableVolumeInfo getVolumeAttributes() {
            return null;
        }

        @Override // android.support.v4.media.session.IMediaSession
        public boolean isCaptioningEnabled() {
            return false;
        }

        public boolean isShuffleModeEnabledRemoved() {
            return false;
        }

        public boolean isTransportControlEnabled() {
            return false;
        }

        public boolean sendMediaButton(KeyEvent keyEvent) {
            return false;
        }

        public void fastForward() {
        }

        public void next() {
        }

        public void pause() {
        }

        public void play() {
        }

        public void prepare() {
        }

        public void previous() {
        }

        public void rewind() {
        }

        public void stop() {
        }

        public void addQueueItem(MediaDescriptionCompat mediaDescriptionCompat) {
        }

        public void rate(RatingCompat ratingCompat) {
        }

        @Override // android.support.v4.media.session.IMediaSession
        public void registerCallbackListener(IMediaControllerCallback iMediaControllerCallback) {
        }

        public void removeQueueItem(MediaDescriptionCompat mediaDescriptionCompat) {
        }

        public void removeQueueItemAt(int i) {
        }

        public void seekTo(long j) {
        }

        public void setCaptioningEnabled(boolean z) {
        }

        public void setPlaybackSpeed(float f) {
        }

        public void setRepeatMode(int i) {
        }

        public void setShuffleMode(int i) {
        }

        public void setShuffleModeEnabledRemoved(boolean z) {
        }

        public void skipToQueueItem(long j) {
        }

        @Override // android.support.v4.media.session.IMediaSession
        public void unregisterCallbackListener(IMediaControllerCallback iMediaControllerCallback) {
        }

        public void addQueueItemAt(MediaDescriptionCompat mediaDescriptionCompat, int i) {
        }

        public void playFromMediaId(String str, Bundle bundle) {
        }

        public void playFromSearch(String str, Bundle bundle) {
        }

        public void playFromUri(Uri uri, Bundle bundle) {
        }

        public void prepareFromMediaId(String str, Bundle bundle) {
        }

        public void prepareFromSearch(String str, Bundle bundle) {
        }

        public void prepareFromUri(Uri uri, Bundle bundle) {
        }

        public void rateWithExtras(RatingCompat ratingCompat, Bundle bundle) {
        }

        public void sendCustomAction(String str, Bundle bundle) {
        }

        public void adjustVolume(int i, int i2, String str) {
        }

        public void setVolumeTo(int i, int i2, String str) {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class Stub extends Binder implements IMediaSession {
        public Stub() {
            attachInterface(this, IMediaSession.DESCRIPTOR);
        }

        public static IMediaSession asInterface(IBinder iBinder) {
            if (iBinder == null) {
                return null;
            }
            IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface(IMediaSession.DESCRIPTOR);
            if (iInterfaceQueryLocalInterface != null && (iInterfaceQueryLocalInterface instanceof IMediaSession)) {
                return (IMediaSession) iInterfaceQueryLocalInterface;
            }
            b bVar = new b();
            bVar.a = iBinder;
            return bVar;
        }

        public abstract /* synthetic */ void addQueueItem(MediaDescriptionCompat mediaDescriptionCompat);

        public abstract /* synthetic */ void addQueueItemAt(MediaDescriptionCompat mediaDescriptionCompat, int i);

        public abstract /* synthetic */ void adjustVolume(int i, int i2, String str);

        public abstract /* synthetic */ void fastForward();

        public abstract /* synthetic */ Bundle getExtras();

        public abstract /* synthetic */ long getFlags();

        public abstract /* synthetic */ PendingIntent getLaunchPendingIntent();

        public abstract /* synthetic */ MediaMetadataCompat getMetadata();

        public abstract /* synthetic */ String getPackageName();

        @Override // android.support.v4.media.session.IMediaSession
        public abstract /* synthetic */ PlaybackStateCompat getPlaybackState();

        public abstract /* synthetic */ List getQueue();

        public abstract /* synthetic */ CharSequence getQueueTitle();

        public abstract /* synthetic */ int getRatingType();

        @Override // android.support.v4.media.session.IMediaSession
        public abstract /* synthetic */ int getRepeatMode();

        @Override // android.support.v4.media.session.IMediaSession
        public abstract /* synthetic */ Bundle getSessionInfo();

        @Override // android.support.v4.media.session.IMediaSession
        public abstract /* synthetic */ int getShuffleMode();

        public abstract /* synthetic */ String getTag();

        public abstract /* synthetic */ ParcelableVolumeInfo getVolumeAttributes();

        @Override // android.support.v4.media.session.IMediaSession
        public abstract /* synthetic */ boolean isCaptioningEnabled();

        public abstract /* synthetic */ boolean isShuffleModeEnabledRemoved();

        public abstract /* synthetic */ boolean isTransportControlEnabled();

        public abstract /* synthetic */ void next();

        @Override // android.os.Binder
        public boolean onTransact(int i, Parcel parcel, Parcel parcel2, int i2) {
            if (i >= 1 && i <= 16777215) {
                parcel.enforceInterface(IMediaSession.DESCRIPTOR);
            }
            if (i == 1598968902) {
                parcel2.writeString(IMediaSession.DESCRIPTOR);
                return true;
            }
            switch (i) {
                case 1:
                    parcel.readString();
                    throw new AssertionError();
                case 2:
                    boolean zSendMediaButton = sendMediaButton((KeyEvent) _Parcel.a(parcel, KeyEvent.CREATOR));
                    parcel2.writeNoException();
                    parcel2.writeInt(zSendMediaButton ? 1 : 0);
                    return true;
                case 3:
                    registerCallbackListener(IMediaControllerCallback.Stub.asInterface(parcel.readStrongBinder()));
                    parcel2.writeNoException();
                    return true;
                case 4:
                    unregisterCallbackListener(IMediaControllerCallback.Stub.asInterface(parcel.readStrongBinder()));
                    parcel2.writeNoException();
                    return true;
                case 5:
                    boolean zIsTransportControlEnabled = isTransportControlEnabled();
                    parcel2.writeNoException();
                    parcel2.writeInt(zIsTransportControlEnabled ? 1 : 0);
                    return true;
                case 6:
                    String packageName = getPackageName();
                    parcel2.writeNoException();
                    parcel2.writeString(packageName);
                    return true;
                case 7:
                    String tag = getTag();
                    parcel2.writeNoException();
                    parcel2.writeString(tag);
                    return true;
                case 8:
                    PendingIntent launchPendingIntent = getLaunchPendingIntent();
                    parcel2.writeNoException();
                    _Parcel.b(parcel2, launchPendingIntent);
                    return true;
                case 9:
                    long flags = getFlags();
                    parcel2.writeNoException();
                    parcel2.writeLong(flags);
                    return true;
                case 10:
                    ParcelableVolumeInfo volumeAttributes = getVolumeAttributes();
                    parcel2.writeNoException();
                    _Parcel.b(parcel2, volumeAttributes);
                    return true;
                case 11:
                    adjustVolume(parcel.readInt(), parcel.readInt(), parcel.readString());
                    parcel2.writeNoException();
                    return true;
                case 12:
                    setVolumeTo(parcel.readInt(), parcel.readInt(), parcel.readString());
                    parcel2.writeNoException();
                    return true;
                case 13:
                    play();
                    parcel2.writeNoException();
                    return true;
                case 14:
                    playFromMediaId(parcel.readString(), (Bundle) _Parcel.a(parcel, Bundle.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 15:
                    playFromSearch(parcel.readString(), (Bundle) _Parcel.a(parcel, Bundle.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 16:
                    playFromUri((Uri) _Parcel.a(parcel, Uri.CREATOR), (Bundle) _Parcel.a(parcel, Bundle.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 17:
                    skipToQueueItem(parcel.readLong());
                    parcel2.writeNoException();
                    return true;
                case 18:
                    pause();
                    parcel2.writeNoException();
                    return true;
                case 19:
                    stop();
                    parcel2.writeNoException();
                    return true;
                case 20:
                    next();
                    parcel2.writeNoException();
                    return true;
                case 21:
                    previous();
                    parcel2.writeNoException();
                    return true;
                case 22:
                    fastForward();
                    parcel2.writeNoException();
                    return true;
                case 23:
                    rewind();
                    parcel2.writeNoException();
                    return true;
                case 24:
                    seekTo(parcel.readLong());
                    parcel2.writeNoException();
                    return true;
                case 25:
                    rate((RatingCompat) _Parcel.a(parcel, RatingCompat.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 26:
                    sendCustomAction(parcel.readString(), (Bundle) _Parcel.a(parcel, Bundle.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 27:
                    MediaMetadataCompat metadata = getMetadata();
                    parcel2.writeNoException();
                    _Parcel.b(parcel2, metadata);
                    return true;
                case 28:
                    PlaybackStateCompat playbackState = getPlaybackState();
                    parcel2.writeNoException();
                    _Parcel.b(parcel2, playbackState);
                    return true;
                case 29:
                    List queue = getQueue();
                    parcel2.writeNoException();
                    if (queue == null) {
                        parcel2.writeInt(-1);
                        return true;
                    }
                    int size = queue.size();
                    parcel2.writeInt(size);
                    for (int i3 = 0; i3 < size; i3++) {
                        _Parcel.b(parcel2, (Parcelable) queue.get(i3));
                    }
                    return true;
                case 30:
                    CharSequence queueTitle = getQueueTitle();
                    parcel2.writeNoException();
                    if (queueTitle == null) {
                        parcel2.writeInt(0);
                        return true;
                    }
                    parcel2.writeInt(1);
                    TextUtils.writeToParcel(queueTitle, parcel2, 1);
                    return true;
                case 31:
                    Bundle extras = getExtras();
                    parcel2.writeNoException();
                    _Parcel.b(parcel2, extras);
                    return true;
                case 32:
                    int ratingType = getRatingType();
                    parcel2.writeNoException();
                    parcel2.writeInt(ratingType);
                    return true;
                case 33:
                    prepare();
                    parcel2.writeNoException();
                    return true;
                case 34:
                    prepareFromMediaId(parcel.readString(), (Bundle) _Parcel.a(parcel, Bundle.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 35:
                    prepareFromSearch(parcel.readString(), (Bundle) _Parcel.a(parcel, Bundle.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 36:
                    prepareFromUri((Uri) _Parcel.a(parcel, Uri.CREATOR), (Bundle) _Parcel.a(parcel, Bundle.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 37:
                    int repeatMode = getRepeatMode();
                    parcel2.writeNoException();
                    parcel2.writeInt(repeatMode);
                    return true;
                case 38:
                    boolean zIsShuffleModeEnabledRemoved = isShuffleModeEnabledRemoved();
                    parcel2.writeNoException();
                    parcel2.writeInt(zIsShuffleModeEnabledRemoved ? 1 : 0);
                    return true;
                case 39:
                    setRepeatMode(parcel.readInt());
                    parcel2.writeNoException();
                    return true;
                case 40:
                    setShuffleModeEnabledRemoved(parcel.readInt() != 0);
                    parcel2.writeNoException();
                    return true;
                case 41:
                    addQueueItem((MediaDescriptionCompat) _Parcel.a(parcel, MediaDescriptionCompat.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 42:
                    addQueueItemAt((MediaDescriptionCompat) _Parcel.a(parcel, MediaDescriptionCompat.CREATOR), parcel.readInt());
                    parcel2.writeNoException();
                    return true;
                case 43:
                    removeQueueItem((MediaDescriptionCompat) _Parcel.a(parcel, MediaDescriptionCompat.CREATOR));
                    parcel2.writeNoException();
                    return true;
                case 44:
                    removeQueueItemAt(parcel.readInt());
                    parcel2.writeNoException();
                    return true;
                case 45:
                    boolean zIsCaptioningEnabled = isCaptioningEnabled();
                    parcel2.writeNoException();
                    parcel2.writeInt(zIsCaptioningEnabled ? 1 : 0);
                    return true;
                case 46:
                    setCaptioningEnabled(parcel.readInt() != 0);
                    parcel2.writeNoException();
                    return true;
                case 47:
                    int shuffleMode = getShuffleMode();
                    parcel2.writeNoException();
                    parcel2.writeInt(shuffleMode);
                    return true;
                case 48:
                    setShuffleMode(parcel.readInt());
                    parcel2.writeNoException();
                    return true;
                case 49:
                    setPlaybackSpeed(parcel.readFloat());
                    parcel2.writeNoException();
                    return true;
                case 50:
                    Bundle sessionInfo = getSessionInfo();
                    parcel2.writeNoException();
                    _Parcel.b(parcel2, sessionInfo);
                    return true;
                case 51:
                    rateWithExtras((RatingCompat) _Parcel.a(parcel, RatingCompat.CREATOR), (Bundle) _Parcel.a(parcel, Bundle.CREATOR));
                    parcel2.writeNoException();
                    return true;
                default:
                    return super.onTransact(i, parcel, parcel2, i2);
            }
        }

        public abstract /* synthetic */ void pause();

        public abstract /* synthetic */ void play();

        public abstract /* synthetic */ void playFromMediaId(String str, Bundle bundle);

        public abstract /* synthetic */ void playFromSearch(String str, Bundle bundle);

        public abstract /* synthetic */ void playFromUri(Uri uri, Bundle bundle);

        public abstract /* synthetic */ void prepare();

        public abstract /* synthetic */ void prepareFromMediaId(String str, Bundle bundle);

        public abstract /* synthetic */ void prepareFromSearch(String str, Bundle bundle);

        public abstract /* synthetic */ void prepareFromUri(Uri uri, Bundle bundle);

        public abstract /* synthetic */ void previous();

        public abstract /* synthetic */ void rate(RatingCompat ratingCompat);

        public abstract /* synthetic */ void rateWithExtras(RatingCompat ratingCompat, Bundle bundle);

        @Override // android.support.v4.media.session.IMediaSession
        public abstract /* synthetic */ void registerCallbackListener(IMediaControllerCallback iMediaControllerCallback);

        public abstract /* synthetic */ void removeQueueItem(MediaDescriptionCompat mediaDescriptionCompat);

        public abstract /* synthetic */ void removeQueueItemAt(int i);

        public abstract /* synthetic */ void rewind();

        public abstract /* synthetic */ void seekTo(long j);

        public abstract /* synthetic */ void sendCustomAction(String str, Bundle bundle);

        public abstract /* synthetic */ boolean sendMediaButton(KeyEvent keyEvent);

        public abstract /* synthetic */ void setCaptioningEnabled(boolean z);

        public abstract /* synthetic */ void setPlaybackSpeed(float f);

        public abstract /* synthetic */ void setRepeatMode(int i);

        public abstract /* synthetic */ void setShuffleMode(int i);

        public abstract /* synthetic */ void setShuffleModeEnabledRemoved(boolean z);

        public abstract /* synthetic */ void setVolumeTo(int i, int i2, String str);

        public abstract /* synthetic */ void skipToQueueItem(long j);

        public abstract /* synthetic */ void stop();

        @Override // android.support.v4.media.session.IMediaSession
        public abstract /* synthetic */ void unregisterCallbackListener(IMediaControllerCallback iMediaControllerCallback);

        @Override // android.os.IInterface
        public IBinder asBinder() {
            return this;
        }
    }
}
