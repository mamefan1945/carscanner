package defpackage;

import androidx.emoji2.text.flatbuffer.FlexBuffers;
import androidx.emoji2.text.flatbuffer.FlexBuffersBuilder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s90 {
    public final int a;
    public final int b;
    public final double c;
    public final long d;
    public final int e;

    public s90(int i, int i2, double d) {
        this.e = i;
        this.a = 3;
        this.b = i2;
        this.c = d;
        this.d = Long.MIN_VALUE;
    }

    public static int a(int i, int i2, long j, int i3, int i4) {
        int i5 = FlexBuffers.FBT_NULL;
        if (i <= 3 || i == 26) {
            return i2;
        }
        for (int i6 = 1; i6 <= 32; i6 *= 2) {
            int iD = FlexBuffersBuilder.d((int) (((long) ((i4 * i6) + ((((~i3) + 1) & (i6 - 1)) + i3))) - j));
            if ((1 << iD) == i6) {
                return iD;
            }
        }
        return 3;
    }

    public s90(int i, int i2, int i3, long j) {
        this.e = i;
        this.a = i2;
        this.b = i3;
        this.d = j;
        this.c = Double.MIN_VALUE;
    }
}
