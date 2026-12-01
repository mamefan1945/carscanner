package defpackage;

import android.animation.FloatEvaluator;
import android.animation.TypeEvaluator;
import android.graphics.Rect;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l7 implements TypeEvaluator {
    public final /* synthetic */ byte a;
    public Object b;

    public /* synthetic */ l7(byte b) {
        this.a = b;
    }

    @Override // android.animation.TypeEvaluator
    public final Object evaluate(float f, Object obj, Object obj2) {
        switch (this.a) {
            case 0:
                ra1[] ra1VarArr = (ra1[]) obj;
                ra1[] ra1VarArr2 = (ra1[]) obj2;
                if (!sa1.a(ra1VarArr, ra1VarArr2)) {
                    jj1.h("Can't interpolate between two incompatible pathData");
                    return null;
                }
                if (!sa1.a((ra1[]) this.b, ra1VarArr)) {
                    this.b = sa1.e(ra1VarArr);
                }
                int i = 0;
                while (true) {
                    int length = ra1VarArr.length;
                    ra1[] ra1VarArr3 = (ra1[]) this.b;
                    if (i >= length) {
                        return ra1VarArr3;
                    }
                    ra1 ra1Var = ra1VarArr3[i];
                    ra1 ra1Var2 = ra1VarArr[i];
                    ra1 ra1Var3 = ra1VarArr2[i];
                    ra1Var.getClass();
                    ra1Var.a = ra1Var2.a;
                    int i2 = 0;
                    while (true) {
                        float[] fArr = ra1Var2.b;
                        if (i2 < fArr.length) {
                            ra1Var.b[i2] = (ra1Var3.b[i2] * f) + ((1.0f - f) * fArr[i2]);
                            i2++;
                        }
                    }
                    i++;
                }
                break;
            case 1:
                float[] fArr2 = (float[]) obj;
                float[] fArr3 = (float[]) obj2;
                float[] fArr4 = (float[]) this.b;
                for (int i3 = 0; i3 < fArr4.length; i3++) {
                    float f2 = fArr2[i3];
                    fArr4[i3] = b2.g(fArr3[i3], f2, f, f2);
                }
                return fArr4;
            case 2:
                float fFloatValue = ((FloatEvaluator) this.b).evaluate(f, (Number) obj, (Number) obj2).floatValue();
                if (fFloatValue < 0.1f) {
                    fFloatValue = qf.HUE_RED;
                }
                return Float.valueOf(fFloatValue);
            default:
                Rect rect = (Rect) obj;
                Rect rect2 = (Rect) obj2;
                int i4 = rect.left;
                int i5 = i4 + ((int) ((rect2.left - i4) * f));
                int i6 = rect.top;
                int i7 = i6 + ((int) ((rect2.top - i6) * f));
                int i8 = rect.right;
                int i9 = i8 + ((int) ((rect2.right - i8) * f));
                int i10 = rect.bottom;
                int i11 = i10 + ((int) ((rect2.bottom - i10) * f));
                Rect rect3 = (Rect) this.b;
                if (rect3 == null) {
                    return new Rect(i5, i7, i9, i11);
                }
                rect3.set(i5, i7, i9, i11);
                return rect3;
        }
    }
}
