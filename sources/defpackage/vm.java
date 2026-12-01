package defpackage;

import android.animation.ValueAnimator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vm implements ValueAnimator.AnimatorUpdateListener {
    public final /* synthetic */ xm a;
    public final /* synthetic */ ym b;

    public vm(ym ymVar, xm xmVar) {
        this.b = ymVar;
        this.a = xmVar;
    }

    @Override // android.animation.ValueAnimator.AnimatorUpdateListener
    public final void onAnimationUpdate(ValueAnimator valueAnimator) {
        float fFloatValue = ((Float) valueAnimator.getAnimatedValue()).floatValue();
        xm xmVar = this.a;
        ym.d(fFloatValue, xmVar);
        ym ymVar = this.b;
        ymVar.a(fFloatValue, xmVar, false);
        ymVar.invalidateSelf();
    }
}
