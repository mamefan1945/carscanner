package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bn extends AnimatorListenerAdapter {
    public final /* synthetic */ byte a;
    public final /* synthetic */ in b;

    public /* synthetic */ bn(in inVar, byte b) {
        this.a = b;
        this.b = inVar;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        byte b = this.a;
        in inVar = this.b;
        switch (b) {
            case 0:
                inVar.b();
                break;
            default:
                hn revealInfo = inVar.getRevealInfo();
                revealInfo.radius = Float.MAX_VALUE;
                inVar.setRevealInfo(revealInfo);
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationStart(Animator animator) {
        switch (this.a) {
            case 0:
                this.b.a();
                break;
            default:
                super.onAnimationStart(animator);
                break;
        }
    }
}
