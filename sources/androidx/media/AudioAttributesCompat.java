package androidx.media;

import android.media.AudioAttributes;
import android.os.Build;
import android.util.SparseIntArray;
import defpackage.b2;
import defpackage.jj1;
import defpackage.va2;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public class AudioAttributesCompat implements va2 {
    public static final int CONTENT_TYPE_MOVIE = 3;
    public static final int CONTENT_TYPE_MUSIC = 2;
    public static final int CONTENT_TYPE_SONIFICATION = 4;
    public static final int CONTENT_TYPE_SPEECH = 1;
    public static final int CONTENT_TYPE_UNKNOWN = 0;
    public static final int FLAG_AUDIBILITY_ENFORCED = 1;
    public static final int FLAG_HW_AV_SYNC = 16;
    public static final int USAGE_ALARM = 4;
    public static final int USAGE_ASSISTANCE_ACCESSIBILITY = 11;
    public static final int USAGE_ASSISTANCE_NAVIGATION_GUIDANCE = 12;
    public static final int USAGE_ASSISTANCE_SONIFICATION = 13;
    public static final int USAGE_ASSISTANT = 16;
    public static final int USAGE_GAME = 14;
    public static final int USAGE_MEDIA = 1;
    public static final int USAGE_NOTIFICATION = 5;
    public static final int USAGE_NOTIFICATION_COMMUNICATION_DELAYED = 9;
    public static final int USAGE_NOTIFICATION_COMMUNICATION_INSTANT = 8;
    public static final int USAGE_NOTIFICATION_COMMUNICATION_REQUEST = 7;
    public static final int USAGE_NOTIFICATION_EVENT = 10;
    public static final int USAGE_NOTIFICATION_RINGTONE = 6;
    public static final int USAGE_UNKNOWN = 0;
    public static final int USAGE_VOICE_COMMUNICATION = 2;
    public static final int USAGE_VOICE_COMMUNICATION_SIGNALLING = 3;
    public static boolean a;
    public AudioAttributesImpl mImpl;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface AttributeContentType {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface AttributeUsage {
    }

    static {
        SparseIntArray sparseIntArray = new SparseIntArray();
        sparseIntArray.put(5, 1);
        sparseIntArray.put(6, 2);
        sparseIntArray.put(7, 2);
        sparseIntArray.put(8, 1);
        sparseIntArray.put(9, 1);
        sparseIntArray.put(10, 1);
    }

    public AudioAttributesCompat(AudioAttributesImpl audioAttributesImpl) {
        this.mImpl = audioAttributesImpl;
    }

    public static int a(int i, int i2, boolean z) {
        if ((i & 1) == 1) {
            if (!z) {
                return 7;
            }
        } else {
            if ((i & 4) == 4) {
                return z ? 0 : 6;
            }
            switch (i2) {
                case 0:
                case 1:
                case 12:
                case 14:
                case 16:
                    return 3;
                case 2:
                    return 0;
                case 3:
                    return z ? 0 : 8;
                case 4:
                    return 4;
                case 5:
                case 7:
                case 8:
                case 9:
                case 10:
                    return 5;
                case 6:
                    return 2;
                case 11:
                    return 10;
                case 13:
                    break;
                case 15:
                default:
                    if (!z) {
                        return 3;
                    }
                    jj1.h(b2.k(i2, "Unknown usage value ", " in audio attributes"));
                    return 0;
            }
        }
        return 1;
    }

    public static void setForceLegacyBehavior(boolean z) {
        a = z;
    }

    public static AudioAttributesCompat wrap(Object obj) {
        if (a) {
            return null;
        }
        return Build.VERSION.SDK_INT >= 26 ? new AudioAttributesCompat(new AudioAttributesImplApi26((AudioAttributes) obj, 0)) : new AudioAttributesCompat(new AudioAttributesImplApi21((AudioAttributes) obj, 0));
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof AudioAttributesCompat)) {
            return false;
        }
        AudioAttributesImpl audioAttributesImpl = this.mImpl;
        AudioAttributesImpl audioAttributesImpl2 = ((AudioAttributesCompat) obj).mImpl;
        if (audioAttributesImpl == null) {
            return audioAttributesImpl2 == null;
        }
        return audioAttributesImpl.equals(audioAttributesImpl2);
    }

    public int getContentType() {
        return this.mImpl.getContentType();
    }

    public int getFlags() {
        return this.mImpl.getFlags();
    }

    public int getLegacyStreamType() {
        return this.mImpl.getLegacyStreamType();
    }

    public int getUsage() {
        return this.mImpl.getUsage();
    }

    public int getVolumeControlStream() {
        return this.mImpl.getVolumeControlStream();
    }

    public final int hashCode() {
        return this.mImpl.hashCode();
    }

    public final String toString() {
        return this.mImpl.toString();
    }

    public Object unwrap() {
        return this.mImpl.getAudioAttributes();
    }

    public AudioAttributesCompat() {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static class Builder {
        public final AudioAttributesImpl.Builder a;

        public Builder(AudioAttributesCompat audioAttributesCompat) {
            if (!AudioAttributesCompat.a) {
                if (Build.VERSION.SDK_INT >= 26) {
                    this.a = new b(audioAttributesCompat.unwrap());
                    return;
                } else {
                    this.a = new a(audioAttributesCompat.unwrap());
                    return;
                }
            }
            c cVar = new c();
            cVar.a = 0;
            cVar.b = 0;
            cVar.c = 0;
            cVar.d = -1;
            cVar.a = audioAttributesCompat.getUsage();
            cVar.b = audioAttributesCompat.getContentType();
            cVar.c = audioAttributesCompat.getFlags();
            cVar.d = audioAttributesCompat.mImpl.getRawLegacyStreamType();
            this.a = cVar;
        }

        public AudioAttributesCompat build() {
            return new AudioAttributesCompat(this.a.build());
        }

        public Builder setContentType(int i) {
            this.a.c(i);
            return this;
        }

        public Builder setFlags(int i) {
            this.a.a(i);
            return this;
        }

        public Builder setLegacyStreamType(int i) {
            this.a.b(i);
            return this;
        }

        public Builder setUsage(int i) {
            this.a.d(i);
            return this;
        }

        public Builder() {
            if (AudioAttributesCompat.a) {
                c cVar = new c();
                cVar.a = 0;
                cVar.b = 0;
                cVar.c = 0;
                cVar.d = -1;
                this.a = cVar;
                return;
            }
            if (Build.VERSION.SDK_INT >= 26) {
                this.a = new b();
            } else {
                this.a = new a();
            }
        }
    }
}
