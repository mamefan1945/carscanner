package androidx.vectordrawable.graphics.drawable;

import android.animation.TypeEvaluator;
import defpackage.b2;
import defpackage.p11;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ArgbEvaluator implements TypeEvaluator<Object> {
    public static final ArgbEvaluator a = new ArgbEvaluator();

    public static ArgbEvaluator getInstance() {
        return a;
    }

    @Override // android.animation.TypeEvaluator
    public Object evaluate(float f, Object obj, Object obj2) {
        int iIntValue = ((Integer) obj).intValue();
        float f2 = ((iIntValue >> 24) & p11.ACTION_MASK) / 255.0f;
        float f3 = ((iIntValue >> 16) & p11.ACTION_MASK) / 255.0f;
        float f4 = ((iIntValue >> 8) & p11.ACTION_MASK) / 255.0f;
        float f5 = (iIntValue & p11.ACTION_MASK) / 255.0f;
        int iIntValue2 = ((Integer) obj2).intValue();
        float f6 = ((iIntValue2 >> 24) & p11.ACTION_MASK) / 255.0f;
        float f7 = ((iIntValue2 >> 16) & p11.ACTION_MASK) / 255.0f;
        float f8 = ((iIntValue2 >> 8) & p11.ACTION_MASK) / 255.0f;
        float f9 = (iIntValue2 & p11.ACTION_MASK) / 255.0f;
        float fPow = (float) Math.pow(f3, 2.2d);
        float fPow2 = (float) Math.pow(f4, 2.2d);
        float fPow3 = (float) Math.pow(f5, 2.2d);
        float fPow4 = (float) Math.pow(f7, 2.2d);
        float fPow5 = (float) Math.pow(f8, 2.2d);
        float fPow6 = (float) Math.pow(f9, 2.2d);
        float fG = b2.g(f6, f2, f, f2);
        float fG2 = b2.g(fPow4, fPow, f, fPow);
        float fG3 = b2.g(fPow5, fPow2, f, fPow2);
        float fG4 = b2.g(fPow6, fPow3, f, fPow3);
        float fPow7 = ((float) Math.pow(fG2, 0.45454545454545453d)) * 255.0f;
        float fPow8 = ((float) Math.pow(fG3, 0.45454545454545453d)) * 255.0f;
        return Integer.valueOf(Math.round(((float) Math.pow(fG4, 0.45454545454545453d)) * 255.0f) | (Math.round(fPow7) << 16) | (Math.round(fG * 255.0f) << 24) | (Math.round(fPow8) << 8));
    }
}
