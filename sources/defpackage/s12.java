package defpackage;

import android.content.Context;
import android.text.TextPaint;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s12 {
    public float c;
    public float d;
    public final WeakReference f;
    public k12 g;
    public final TextPaint a = new TextPaint(1);
    public final em b = new em(this, (byte) 1);
    public boolean e = true;

    public s12(r12 r12Var) {
        this.f = new WeakReference(null);
        this.f = new WeakReference(r12Var);
    }

    public final float a(String str) {
        if (!this.e) {
            return this.c;
        }
        b(str);
        return this.c;
    }

    public final void b(String str) {
        TextPaint textPaint = this.a;
        float fAbs = qf.HUE_RED;
        this.c = str == null ? 0.0f : textPaint.measureText((CharSequence) str, 0, str.length());
        if (str != null) {
            fAbs = Math.abs(textPaint.getFontMetrics().ascent);
        }
        this.d = fAbs;
        this.e = false;
    }

    public final void c(k12 k12Var, Context context) {
        if (this.g != k12Var) {
            this.g = k12Var;
            WeakReference weakReference = this.f;
            if (k12Var != null) {
                TextPaint textPaint = this.a;
                em emVar = this.b;
                k12Var.f(context, textPaint, emVar);
                r12 r12Var = (r12) weakReference.get();
                if (r12Var != null) {
                    textPaint.drawableState = r12Var.getState();
                }
                k12Var.e(context, textPaint, emVar);
                this.e = true;
            }
            r12 r12Var2 = (r12) weakReference.get();
            if (r12Var2 != null) {
                r12Var2.onTextSizeChange();
                r12Var2.onStateChange(r12Var2.getState());
            }
        }
    }
}
