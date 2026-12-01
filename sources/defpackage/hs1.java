package defpackage;

import android.animation.Animator;
import android.animation.AnimatorSet;
import android.animation.TimeInterpolator;
import android.animation.ValueAnimator;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.view.View;
import android.view.ViewGroup;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.ImageButton;
import android.widget.TextView;
import androidx.appcompat.graphics.drawable.DrawerArrowDrawable;
import androidx.appcompat.widget.ActionMenuView;
import androidx.appcompat.widget.Toolbar;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.ViewCompat;
import com.google.android.material.appbar.MaterialToolbar;
import com.google.android.material.internal.ClippableRoundedCornerLayout;
import com.google.android.material.internal.TouchObserverFrameLayout;
import com.google.android.material.search.SearchBar;
import com.google.android.material.search.SearchView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hs1 {
    public final SearchView a;
    public final View b;
    public final ClippableRoundedCornerLayout c;
    public final FrameLayout d;
    public final FrameLayout e;
    public final MaterialToolbar f;
    public final Toolbar g;
    public final TextView h;
    public final EditText i;
    public final ImageButton j;
    public final View k;
    public final TouchObserverFrameLayout l;
    public final mx0 m;
    public AnimatorSet n;
    public SearchBar o;

    public hs1(SearchView searchView) {
        this.a = searchView;
        this.b = searchView.a;
        ClippableRoundedCornerLayout clippableRoundedCornerLayout = searchView.b;
        this.c = clippableRoundedCornerLayout;
        this.d = searchView.e;
        this.e = searchView.f;
        this.f = searchView.g;
        this.g = searchView.h;
        this.h = searchView.i;
        this.i = searchView.j;
        this.j = searchView.k;
        this.k = searchView.l;
        this.l = searchView.m;
        this.m = new mx0(clippableRoundedCornerLayout);
    }

    public final void a(AnimatorSet animatorSet) {
        ImageButton imageButtonB = t32.b(this.f);
        if (imageButtonB == null) {
            return;
        }
        Drawable drawableUnwrap = DrawableCompat.unwrap(imageButtonB.getDrawable());
        if (!this.a.v) {
            if (drawableUnwrap instanceof DrawerArrowDrawable) {
                ((DrawerArrowDrawable) drawableUnwrap).setProgress(1.0f);
            }
            if (drawableUnwrap instanceof q80) {
                ((q80) drawableUnwrap).a(1.0f);
                return;
            }
            return;
        }
        if (drawableUnwrap instanceof DrawerArrowDrawable) {
            ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f);
            valueAnimatorOfFloat.addUpdateListener(new b10((DrawerArrowDrawable) drawableUnwrap, (byte) 5));
            animatorSet.playTogether(valueAnimatorOfFloat);
        }
        if (drawableUnwrap instanceof q80) {
            ValueAnimator valueAnimatorOfFloat2 = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f);
            valueAnimatorOfFloat2.addUpdateListener(new b10((q80) drawableUnwrap, (byte) 4));
            animatorSet.playTogether(valueAnimatorOfFloat2);
        }
    }

    public final AnimatorSet b(boolean z) {
        AnimatorSet animatorSet = new AnimatorSet();
        MaterialToolbar materialToolbar = this.f;
        ImageButton imageButtonB = t32.b(materialToolbar);
        byte b = 20;
        if (imageButtonB != null) {
            ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(e(imageButtonB), qf.HUE_RED);
            valueAnimatorOfFloat.addUpdateListener(new f21(new kq0(b), imageButtonB));
            ValueAnimator valueAnimatorOfFloat2 = ValueAnimator.ofFloat(f(), qf.HUE_RED);
            valueAnimatorOfFloat2.addUpdateListener(f21.a(imageButtonB));
            animatorSet.playTogether(valueAnimatorOfFloat, valueAnimatorOfFloat2);
        }
        ActionMenuView actionMenuViewA = t32.a(materialToolbar);
        if (actionMenuViewA != null) {
            ValueAnimator valueAnimatorOfFloat3 = ValueAnimator.ofFloat(d(actionMenuViewA), qf.HUE_RED);
            valueAnimatorOfFloat3.addUpdateListener(new f21(new kq0(b), actionMenuViewA));
            ValueAnimator valueAnimatorOfFloat4 = ValueAnimator.ofFloat(f(), qf.HUE_RED);
            valueAnimatorOfFloat4.addUpdateListener(f21.a(actionMenuViewA));
            animatorSet.playTogether(valueAnimatorOfFloat3, valueAnimatorOfFloat4);
        }
        animatorSet.setDuration(z ? 300L : 250L);
        animatorSet.setInterpolator(yl1.a(z, k7.FAST_OUT_SLOW_IN_INTERPOLATOR));
        return animatorSet;
    }

    public final AnimatorSet c(boolean z) {
        AnimatorSet animatorSet = new AnimatorSet();
        if (this.n == null) {
            AnimatorSet animatorSet2 = new AnimatorSet();
            a(animatorSet2);
            animatorSet2.setDuration(z ? 300L : 250L);
            animatorSet2.setInterpolator(yl1.a(z, k7.FAST_OUT_SLOW_IN_INTERPOLATOR));
            animatorSet.playTogether(animatorSet2, b(z));
        }
        TimeInterpolator timeInterpolator = z ? k7.LINEAR_INTERPOLATOR : k7.FAST_OUT_SLOW_IN_INTERPOLATOR;
        ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f);
        valueAnimatorOfFloat.setDuration(z ? 300L : 250L);
        valueAnimatorOfFloat.setInterpolator(yl1.a(z, timeInterpolator));
        byte b = 23;
        valueAnimatorOfFloat.addUpdateListener(new f21(new kq0(b), this.b));
        mx0 mx0Var = this.m;
        Rect rect = mx0Var.f;
        Rect rectA = mx0Var.g;
        SearchView searchView = this.a;
        if (rect == null) {
            rect = new Rect(searchView.getLeft(), searchView.getTop(), searchView.getRight(), searchView.getBottom());
        }
        ClippableRoundedCornerLayout clippableRoundedCornerLayout = this.c;
        if (rectA == null) {
            rectA = vd2.a(clippableRoundedCornerLayout, this.o);
        }
        final Rect rect2 = new Rect(rectA);
        final float cornerSize = this.o.getCornerSize();
        final float fMax = Math.max(clippableRoundedCornerLayout.getCornerRadius(), mx0Var.d());
        ValueAnimator valueAnimatorOfObject = ValueAnimator.ofObject(new hj1(rect2), rectA, rect);
        valueAnimatorOfObject.addUpdateListener(new ValueAnimator.AnimatorUpdateListener() { // from class: gs1
            @Override // android.animation.ValueAnimator.AnimatorUpdateListener
            public final void onAnimationUpdate(ValueAnimator valueAnimator) {
                float fA = k7.a(cornerSize, fMax, valueAnimator.getAnimatedFraction());
                ClippableRoundedCornerLayout clippableRoundedCornerLayout2 = this.a.c;
                clippableRoundedCornerLayout2.getClass();
                Rect rect3 = rect2;
                clippableRoundedCornerLayout2.a(rect3.left, rect3.top, rect3.right, rect3.bottom, fA);
            }
        });
        valueAnimatorOfObject.setDuration(z ? 300L : 250L);
        TimeInterpolator timeInterpolator2 = k7.FAST_OUT_SLOW_IN_INTERPOLATOR;
        valueAnimatorOfObject.setInterpolator(yl1.a(z, timeInterpolator2));
        ValueAnimator valueAnimatorOfFloat2 = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f);
        valueAnimatorOfFloat2.setDuration(z ? 50L : 42L);
        valueAnimatorOfFloat2.setStartDelay(z ? 250L : 0L);
        TimeInterpolator timeInterpolator3 = k7.LINEAR_INTERPOLATOR;
        valueAnimatorOfFloat2.setInterpolator(yl1.a(z, timeInterpolator3));
        valueAnimatorOfFloat2.addUpdateListener(new f21(new kq0(b), this.j));
        AnimatorSet animatorSet3 = new AnimatorSet();
        ValueAnimator valueAnimatorOfFloat3 = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f);
        valueAnimatorOfFloat3.setDuration(z ? 150L : 83L);
        valueAnimatorOfFloat3.setStartDelay(z ? 75L : 0L);
        valueAnimatorOfFloat3.setInterpolator(yl1.a(z, timeInterpolator3));
        View view = this.k;
        TouchObserverFrameLayout touchObserverFrameLayout = this.l;
        valueAnimatorOfFloat3.addUpdateListener(new f21(new kq0(b), view, touchObserverFrameLayout));
        ValueAnimator valueAnimatorOfFloat4 = ValueAnimator.ofFloat((touchObserverFrameLayout.getHeight() * 0.050000012f) / 2.0f, qf.HUE_RED);
        valueAnimatorOfFloat4.setDuration(z ? 300L : 250L);
        valueAnimatorOfFloat4.setInterpolator(yl1.a(z, timeInterpolator2));
        valueAnimatorOfFloat4.addUpdateListener(f21.a(view));
        ValueAnimator valueAnimatorOfFloat5 = ValueAnimator.ofFloat(0.95f, 1.0f);
        valueAnimatorOfFloat5.setDuration(z ? 300L : 250L);
        valueAnimatorOfFloat5.setInterpolator(yl1.a(z, timeInterpolator2));
        valueAnimatorOfFloat5.addUpdateListener(new f21(new kq0((byte) 22), touchObserverFrameLayout));
        animatorSet3.playTogether(valueAnimatorOfFloat3, valueAnimatorOfFloat4, valueAnimatorOfFloat5);
        Animator animatorH = h(this.d, z, false);
        Toolbar toolbar = this.g;
        Animator animatorH2 = h(toolbar, z, false);
        ValueAnimator valueAnimatorOfFloat6 = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f);
        valueAnimatorOfFloat6.setDuration(z ? 300L : 250L);
        valueAnimatorOfFloat6.setInterpolator(yl1.a(z, timeInterpolator2));
        if (searchView.w) {
            valueAnimatorOfFloat6.addUpdateListener(new r80(t32.a(toolbar), t32.a(this.f)));
        }
        animatorSet.playTogether(valueAnimatorOfFloat, valueAnimatorOfObject, valueAnimatorOfFloat2, animatorSet3, animatorH, animatorH2, valueAnimatorOfFloat6, h(this.i, z, true), h(this.h, z, true));
        animatorSet.addListener(new p80(this, z));
        return animatorSet;
    }

    public final int d(View view) {
        int marginEnd = ((ViewGroup.MarginLayoutParams) view.getLayoutParams()).getMarginEnd();
        boolean zF = vd2.f(this.o);
        SearchBar searchBar = this.o;
        return zF ? searchBar.getLeft() - marginEnd : (searchBar.getRight() - this.a.getWidth()) + marginEnd;
    }

    public final int e(View view) {
        int marginStart = ((ViewGroup.MarginLayoutParams) view.getLayoutParams()).getMarginStart();
        int paddingStart = ViewCompat.getPaddingStart(this.o);
        boolean zF = vd2.f(this.o);
        SearchBar searchBar = this.o;
        return zF ? ((searchBar.getWidth() - this.o.getRight()) + marginStart) - paddingStart : (searchBar.getLeft() - marginStart) + paddingStart;
    }

    public final int f() {
        FrameLayout frameLayout = this.e;
        return ((this.o.getBottom() + this.o.getTop()) / 2) - ((frameLayout.getBottom() + frameLayout.getTop()) / 2);
    }

    public final AnimatorSet g(boolean z) {
        AnimatorSet animatorSet = new AnimatorSet();
        ClippableRoundedCornerLayout clippableRoundedCornerLayout = this.c;
        ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(clippableRoundedCornerLayout.getHeight(), qf.HUE_RED);
        valueAnimatorOfFloat.addUpdateListener(f21.a(clippableRoundedCornerLayout));
        animatorSet.playTogether(valueAnimatorOfFloat);
        a(animatorSet);
        animatorSet.setInterpolator(yl1.a(z, k7.FAST_OUT_SLOW_IN_INTERPOLATOR));
        animatorSet.setDuration(z ? 350L : 300L);
        return animatorSet;
    }

    public final AnimatorSet h(View view, boolean z, boolean z2) {
        ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(z2 ? e(view) : d(view), qf.HUE_RED);
        valueAnimatorOfFloat.addUpdateListener(new f21(new kq0((byte) 20), view));
        ValueAnimator valueAnimatorOfFloat2 = ValueAnimator.ofFloat(f(), qf.HUE_RED);
        valueAnimatorOfFloat2.addUpdateListener(f21.a(view));
        AnimatorSet animatorSet = new AnimatorSet();
        animatorSet.playTogether(valueAnimatorOfFloat, valueAnimatorOfFloat2);
        animatorSet.setDuration(z ? 300L : 250L);
        animatorSet.setInterpolator(yl1.a(z, k7.FAST_OUT_SLOW_IN_INTERPOLATOR));
        return animatorSet;
    }

    public final AnimatorSet i() {
        SearchBar searchBar = this.o;
        SearchView searchView = this.a;
        if (searchBar != null) {
            if (searchView.b()) {
                searchView.a();
            }
            AnimatorSet animatorSetC = c(false);
            animatorSetC.addListener(new fs1(this, (byte) 1));
            animatorSetC.start();
            return animatorSetC;
        }
        if (searchView.b()) {
            searchView.a();
        }
        AnimatorSet animatorSetG = g(false);
        animatorSetG.addListener(new fs1(this, (byte) 3));
        animatorSetG.start();
        return animatorSetG;
    }

    public final void j(float f) {
        ActionMenuView actionMenuViewA;
        this.j.setAlpha(f);
        this.k.setAlpha(f);
        this.l.setAlpha(f);
        if (!this.a.w || (actionMenuViewA = t32.a(this.f)) == null) {
            return;
        }
        actionMenuViewA.setAlpha(f);
    }
}
