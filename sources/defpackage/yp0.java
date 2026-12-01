package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yp0 {
    public int a;
    public Object b;
    public Object c;

    public yp0() {
        int[] iArr = new int[101];
        this.b = iArr;
        float[][] fArr = new float[101][];
        this.c = fArr;
        Arrays.fill(iArr, 999);
        Arrays.fill(fArr, (Object) null);
        this.a = 0;
    }

    public void a(int i, float[] fArr) {
        int i2;
        int[] iArr = (int[]) this.b;
        float[][] fArr2 = (float[][]) this.c;
        if (fArr2[i] != null) {
            fArr2[i] = null;
            int i3 = 0;
            int i4 = 0;
            while (true) {
                i2 = this.a;
                if (i3 >= i2) {
                    break;
                }
                if (i == iArr[i3]) {
                    iArr[i3] = 999;
                    i4++;
                }
                if (i3 != i4) {
                    iArr[i3] = iArr[i4];
                }
                i4++;
                i3++;
            }
            this.a = i2 - 1;
        }
        fArr2[i] = fArr;
        int i5 = this.a;
        this.a = i5 + 1;
        iArr[i5] = i;
        Arrays.sort(iArr);
    }
}
