package androidx.media;

import defpackage.b2;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AudioAttributesImplBase implements AudioAttributesImpl {
    public int mContentType;
    public int mFlags;
    public int mLegacyStream;
    public int mUsage;

    public AudioAttributesImplBase() {
        this.mUsage = 0;
        this.mContentType = 0;
        this.mFlags = 0;
        this.mLegacyStream = -1;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof AudioAttributesImplBase)) {
            return false;
        }
        AudioAttributesImplBase audioAttributesImplBase = (AudioAttributesImplBase) obj;
        return this.mContentType == audioAttributesImplBase.getContentType() && this.mFlags == audioAttributesImplBase.getFlags() && this.mUsage == audioAttributesImplBase.getUsage() && this.mLegacyStream == audioAttributesImplBase.mLegacyStream;
    }

    @Override // androidx.media.AudioAttributesImpl
    public Object getAudioAttributes() {
        return null;
    }

    @Override // androidx.media.AudioAttributesImpl
    public int getContentType() {
        return this.mContentType;
    }

    @Override // androidx.media.AudioAttributesImpl
    public int getFlags() {
        int i = this.mFlags;
        int legacyStreamType = getLegacyStreamType();
        if (legacyStreamType == 6) {
            i |= 4;
        } else if (legacyStreamType == 7) {
            i |= 1;
        }
        return i & 273;
    }

    @Override // androidx.media.AudioAttributesImpl
    public int getLegacyStreamType() {
        int i = this.mLegacyStream;
        return i != -1 ? i : AudioAttributesCompat.a(this.mFlags, this.mUsage, false);
    }

    @Override // androidx.media.AudioAttributesImpl
    public int getRawLegacyStreamType() {
        return this.mLegacyStream;
    }

    @Override // androidx.media.AudioAttributesImpl
    public int getUsage() {
        return this.mUsage;
    }

    @Override // androidx.media.AudioAttributesImpl
    public int getVolumeControlStream() {
        return AudioAttributesCompat.a(this.mFlags, this.mUsage, true);
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Integer.valueOf(this.mContentType), Integer.valueOf(this.mFlags), Integer.valueOf(this.mUsage), Integer.valueOf(this.mLegacyStream)});
    }

    public final String toString() {
        String strJ;
        StringBuilder sb = new StringBuilder("AudioAttributesCompat:");
        if (this.mLegacyStream != -1) {
            sb.append(" stream=");
            sb.append(this.mLegacyStream);
            sb.append(" derived");
        }
        sb.append(" usage=");
        int i = this.mUsage;
        int i2 = AudioAttributesCompat.CONTENT_TYPE_UNKNOWN;
        switch (i) {
            case 0:
                strJ = "USAGE_UNKNOWN";
                break;
            case 1:
                strJ = "USAGE_MEDIA";
                break;
            case 2:
                strJ = "USAGE_VOICE_COMMUNICATION";
                break;
            case 3:
                strJ = "USAGE_VOICE_COMMUNICATION_SIGNALLING";
                break;
            case 4:
                strJ = "USAGE_ALARM";
                break;
            case 5:
                strJ = "USAGE_NOTIFICATION";
                break;
            case 6:
                strJ = "USAGE_NOTIFICATION_RINGTONE";
                break;
            case 7:
                strJ = "USAGE_NOTIFICATION_COMMUNICATION_REQUEST";
                break;
            case 8:
                strJ = "USAGE_NOTIFICATION_COMMUNICATION_INSTANT";
                break;
            case 9:
                strJ = "USAGE_NOTIFICATION_COMMUNICATION_DELAYED";
                break;
            case 10:
                strJ = "USAGE_NOTIFICATION_EVENT";
                break;
            case 11:
                strJ = "USAGE_ASSISTANCE_ACCESSIBILITY";
                break;
            case 12:
                strJ = "USAGE_ASSISTANCE_NAVIGATION_GUIDANCE";
                break;
            case 13:
                strJ = "USAGE_ASSISTANCE_SONIFICATION";
                break;
            case 14:
                strJ = "USAGE_GAME";
                break;
            case 15:
            default:
                strJ = b2.j(i, "unknown usage ");
                break;
            case 16:
                strJ = "USAGE_ASSISTANT";
                break;
        }
        sb.append(strJ);
        sb.append(" content=");
        sb.append(this.mContentType);
        sb.append(" flags=0x");
        sb.append(Integer.toHexString(this.mFlags).toUpperCase());
        return sb.toString();
    }

    public AudioAttributesImplBase(int i, int i2, int i3, int i4) {
        this.mContentType = i;
        this.mFlags = i2;
        this.mUsage = i3;
        this.mLegacyStream = i4;
    }
}
