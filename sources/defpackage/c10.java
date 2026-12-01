package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.graphics.drawable.Drawable;
import android.view.View;
import androidx.core.view.ViewPropertyAnimatorListener;
import androidx.core.view.WindowInsetsAnimationCompat;
import androidx.core.view.g;
import androidx.drawerlayout.widget.DrawerLayout;
import androidx.transition.Transition;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c10 extends AnimatorListenerAdapter {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;

    public c10(Transition transition, ib ibVar) {
        this.a = (byte) 2;
        this.c = transition;
        this.b = ibVar;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationCancel(Animator animator) {
        switch (this.a) {
            case 3:
                ((ViewPropertyAnimatorListener) this.b).onAnimationCancel((View) this.c);
                break;
            default:
                super.onAnimationCancel(animator);
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        byte b = this.a;
        Object obj = this.c;
        Object obj2 = this.b;
        switch (b) {
            case 0:
                DrawerLayout drawerLayout = (DrawerLayout) obj2;
                drawerLayout.closeDrawer((View) obj, false);
                drawerLayout.setScrimColor(-1728053248);
                break;
            case 1:
                ((in) obj2).setCircularRevealOverlayDrawable(null);
                break;
            case 2:
                ((ib) obj2).remove(animator);
                ((Transition) obj).x.remove(animator);
                break;
            case 3:
                ((ViewPropertyAnimatorListener) obj2).onAnimationEnd((View) obj);
                break;
            default:
                WindowInsetsAnimationCompat windowInsetsAnimationCompat = (WindowInsetsAnimationCompat) obj2;
                windowInsetsAnimationCompat.setFraction(1.0f);
                g.i((View) obj, windowInsetsAnimationCompat);
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationStart(Animator animator) {
        byte b = this.a;
        Object obj = this.b;
        Object obj2 = this.c;
        switch (b) {
            case 1:
                ((in) obj).setCircularRevealOverlayDrawable((Drawable) obj2);
                break;
            case 2:
                ((Transition) obj2).x.add(animator);
                break;
            case 3:
                ((ViewPropertyAnimatorListener) obj).onAnimationStart((View) obj2);
                break;
            default:
                super.onAnimationStart(animator);
                break;
        }
    }

    public /* synthetic */ c10(Object obj, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
    }
}
