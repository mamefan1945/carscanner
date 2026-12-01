package androidx.media;

import android.util.Log;
import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c implements AudioAttributesImpl.Builder {
    public int a;
    public int b;
    public int c;
    public int d;

    @Override // androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl.Builder a(int i) {
        this.c = (i & 1023) | this.c;
        return this;
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    @Override // androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl.Builder b(int i) {
        if (i == 10) {
            jj1.h("STREAM_ACCESSIBILITY is not a legacy stream type that was used for audio playback");
            return null;
        }
        this.d = i;
        int i2 = 2;
        switch (i) {
            case 0:
                this.b = 1;
                break;
            case 1:
                this.b = 4;
                break;
            case 2:
                this.b = 4;
                break;
            case 3:
                this.b = 2;
                break;
            case 4:
                this.b = 4;
                break;
            case 5:
                this.b = 4;
                break;
            case 6:
                this.b = 1;
                this.c |= 4;
                break;
            case 7:
                this.c |= 1;
                this.b = 4;
                break;
            case 8:
                this.b = 4;
                break;
            case 9:
                this.b = 4;
                break;
            case 10:
                this.b = 1;
                break;
            default:
                Log.e("AudioAttributesCompat", "Invalid stream type " + i + " for AudioAttributesCompat");
                break;
        }
        switch (i) {
            case 0:
            case 6:
                break;
            case 1:
            case 7:
                i2 = 13;
                break;
            case 2:
                i2 = 6;
                break;
            case 3:
                i2 = 1;
                break;
            case 4:
                i2 = 4;
                break;
            case 5:
                i2 = 5;
                break;
            case 8:
                i2 = 3;
                break;
            case 9:
            default:
                i2 = 0;
                break;
            case 10:
                i2 = 11;
                break;
        }
        this.a = i2;
        return this;
    }

    @Override // androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl build() {
        return new AudioAttributesImplBase(this.b, this.c, this.a, this.d);
    }

    @Override // androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl.Builder c(int i) {
        if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4) {
            this.b = i;
            return this;
        }
        this.b = 0;
        return this;
    }

    @Override // androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl.Builder d(int i) {
        switch (i) {
            case 0:
            case 1:
            case 2:
            case 3:
            case 4:
            case 5:
            case 6:
            case 7:
            case 8:
            case 9:
            case 10:
            case 11:
            case 12:
            case 13:
            case 14:
            case 15:
                this.a = i;
                break;
            case 16:
                this.a = 12;
                break;
            default:
                this.a = 0;
                break;
        }
        return this;
    }
}
