package defpackage;

import android.animation.ValueAnimator;
import android.os.RemoteException;
import android.os.SystemClock;
import android.view.Menu;
import android.view.MotionEvent;
import android.view.View;
import android.view.Window;
import android.view.animation.AnimationUtils;
import androidx.appcompat.app.e;
import androidx.appcompat.app.g;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.widget.SearchView;
import androidx.appcompat.widget.Toolbar;
import androidx.core.view.ViewCompat;
import androidx.fragment.app.DialogFragment;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.g0;
import androidx.lifecycle.LiveData;
import androidx.media.h;
import androidx.recyclerview.widget.StaggeredGridLayoutManager;
import androidx.recyclerview.widget.n;
import androidx.viewpager.widget.ViewPager;
import com.bumptech.glide.RequestManager;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.internal.zabk;
import com.google.android.gms.tasks.OnCanceledListener;
import com.google.android.material.bottomsheet.BottomSheetBehavior;
import com.google.android.material.internal.CheckableImageButton;
import com.google.android.material.textfield.TextInputLayout;
import java.util.Objects;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.TimeUnit;
import kotlinx.coroutines.android.HandlerDispatcherKt;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h2 implements Runnable {
    public final /* synthetic */ byte a;
    public Object b;

    public h2(bk2 bk2Var) {
        this.a = (byte) 23;
        Objects.requireNonNull(bk2Var);
        this.b = bk2Var;
    }

    private final void a() {
        Object obj;
        synchronized (((LiveData) this.b).a) {
            obj = ((LiveData) this.b).f;
            ((LiveData) this.b).f = LiveData.k;
        }
        ((LiveData) this.b).setValue(obj);
    }

    @Override // java.lang.Runnable
    public final void run() {
        t33 t33Var;
        d13 d13Var;
        switch (this.a) {
            case 0:
                j2 j2Var = (j2) this.b;
                while (!j2Var.f) {
                    try {
                        j2Var.b((i2) j2Var.d.remove());
                    } catch (InterruptedException unused) {
                        Thread.currentThread().interrupt();
                    }
                }
                return;
            case 1:
                e eVar = (e) this.b;
                if ((eVar.a0 & 1) != 0) {
                    eVar.n(0);
                }
                if ((eVar.a0 & 4096) != 0) {
                    eVar.n(108);
                }
                eVar.Z = false;
                eVar.a0 = 0;
                return;
            case 2:
                bd bdVar = (bd) this.b;
                l10 l10Var = bdVar.c;
                ad adVar = bdVar.a;
                if (bdVar.n) {
                    if (bdVar.l) {
                        bdVar.l = false;
                        long jCurrentAnimationTimeMillis = AnimationUtils.currentAnimationTimeMillis();
                        adVar.e = jCurrentAnimationTimeMillis;
                        adVar.g = -1L;
                        adVar.f = jCurrentAnimationTimeMillis;
                        adVar.h = 0.5f;
                    }
                    if ((adVar.g > 0 && AnimationUtils.currentAnimationTimeMillis() > adVar.g + ((long) adVar.i)) || !bdVar.e()) {
                        bdVar.n = false;
                        return;
                    }
                    if (bdVar.m) {
                        bdVar.m = false;
                        long jUptimeMillis = SystemClock.uptimeMillis();
                        MotionEvent motionEventObtain = MotionEvent.obtain(jUptimeMillis, jUptimeMillis, 3, qf.HUE_RED, qf.HUE_RED, 0);
                        l10Var.onTouchEvent(motionEventObtain);
                        motionEventObtain.recycle();
                    }
                    if (adVar.f == 0) {
                        t31.b("Cannot compute scroll delta before calling start()");
                        return;
                    }
                    long jCurrentAnimationTimeMillis2 = AnimationUtils.currentAnimationTimeMillis();
                    float fA = adVar.a(jCurrentAnimationTimeMillis2);
                    long j = jCurrentAnimationTimeMillis2 - adVar.f;
                    adVar.f = jCurrentAnimationTimeMillis2;
                    ((et0) bdVar).q.scrollListBy((int) (j * ((fA * 4.0f) + ((-4.0f) * fA * fA)) * adVar.d));
                    ViewCompat.postOnAnimation(l10Var, this);
                    return;
                }
                return;
            case 3:
                rg rgVar = (rg) this.b;
                rgVar.c = false;
                BottomSheetBehavior bottomSheetBehavior = (BottomSheetBehavior) rgVar.e;
                ub2 ub2Var = bottomSheetBehavior.O;
                if (ub2Var != null && ub2Var.h()) {
                    rgVar.a(rgVar.b);
                    return;
                } else {
                    if (bottomSheetBehavior.M == 2) {
                        bottomSheetBehavior.j(rgVar.b);
                        return;
                    }
                    return;
                }
            case 4:
                DialogFragment dialogFragment = (DialogFragment) this.b;
                dialogFragment.mOnDismissListener.onDismiss(dialogFragment.mDialog);
                return;
            case 5:
                c7 c7Var = (c7) this.b;
                c7Var.a(true);
                c7Var.invalidateSelf();
                return;
            case 6:
                l10 l10Var2 = (l10) this.b;
                l10Var2.l = null;
                l10Var2.drawableStateChanged();
                return;
            case 7:
                n nVar = (n) this.b;
                ValueAnimator valueAnimator = nVar.z;
                byte b = nVar.A;
                if (b == 1) {
                    valueAnimator.cancel();
                } else if (b != 2) {
                    return;
                }
                nVar.A = (byte) 3;
                valueAnimator.setFloatValues(((Float) valueAnimator.getAnimatedValue()).floatValue(), qf.HUE_RED);
                valueAnimator.setDuration(500L);
                valueAnimator.start();
                return;
            case 8:
                g0 g0Var = (g0) this.b;
                if (g0Var.b.isEmpty()) {
                    return;
                }
                g0Var.e();
                return;
            case 9:
                ((FragmentManager) this.b).y(true);
                return;
            case 10:
                HandlerDispatcherKt.b((gj) this.b);
                return;
            case 11:
                a();
                return;
            case 12:
                h hVar = (h) this.b;
                hVar.a.e.remove(((hy0) hVar.callbacks).a.getBinder());
                return;
            case 13:
                ((View) this.b).setNestedScrollingEnabled(true);
                return;
            case 14:
                RequestManager requestManager = (RequestManager) this.b;
                requestManager.a.d(requestManager);
                return;
            case 15:
                ((SearchView) this.b).updateFocusedState();
                return;
            case 16:
                ((StaggeredGridLayoutManager) this.b).d();
                return;
            case 17:
                CheckableImageButton checkableImageButton = ((TextInputLayout) this.b).endLayout.g;
                checkableImageButton.performClick();
                checkableImageButton.jumpDrawablesToCurrentState();
                return;
            case 18:
                ((Toolbar) this.b).showOverflowMenu();
                return;
            case 19:
                g gVar = (g) this.b;
                Window.Callback callback = gVar.b;
                Menu menuB = gVar.b();
                MenuBuilder menuBuilder = menuB instanceof MenuBuilder ? (MenuBuilder) menuB : null;
                if (menuBuilder != null) {
                    menuBuilder.stopDispatchingItemsChanged();
                }
                try {
                    menuB.clear();
                    if (!callback.onCreatePanelMenu(0, menuB) || !callback.onPreparePanel(0, null, menuB)) {
                        menuB.clear();
                    }
                    if (menuBuilder != null) {
                        return;
                    } else {
                        return;
                    }
                } finally {
                    if (menuBuilder != null) {
                        menuBuilder.startDispatchingItemsChanged();
                    }
                }
                break;
            case 20:
                ((ub2) this.b).q(0);
                return;
            case 21:
                ViewPager viewPager = (ViewPager) this.b;
                viewPager.setScrollState(0);
                viewPager.populate();
                return;
            case 22:
                ((zabk) this.b).a();
                return;
            case 23:
                ((bk2) this.b).h.a(new ConnectionResult(4));
                return;
            case 24:
                r43 r43Var = (r43) this.b;
                if (r43Var == null || (t33Var = r43Var.h) == null) {
                    return;
                }
                this.b = null;
                if (t33Var.isDone()) {
                    Object obj = r43Var.a;
                    if (obj == null) {
                        if (t33Var.isDone()) {
                            if (p13.g.z(r43Var, null, r43.g(t33Var))) {
                                r43.i(r43Var);
                                return;
                            }
                            return;
                        }
                        b13 b13Var = new b13(r43Var, t33Var);
                        if (p13.g.z(r43Var, null, b13Var)) {
                            try {
                                t33Var.a(b13Var, i23.zza);
                                return;
                            } catch (Throwable th) {
                                try {
                                    d13Var = new d13(th);
                                    break;
                                } catch (Error | Exception unused2) {
                                    d13Var = d13.b;
                                }
                                p13.g.z(r43Var, b13Var, d13Var);
                                return;
                            }
                        }
                        obj = r43Var.a;
                    }
                    if (obj instanceof a13) {
                        t33Var.cancel(((a13) obj).a);
                        return;
                    }
                    return;
                }
                try {
                    ScheduledFuture scheduledFuture = r43Var.i;
                    r43Var.i = null;
                    String str = "Timed out";
                    if (scheduledFuture != null) {
                        try {
                            long jAbs = Math.abs(scheduledFuture.getDelay(TimeUnit.MILLISECONDS));
                            if (jAbs > 10) {
                                str = "Timed out (timeout delayed by " + jAbs + " ms after scheduled time)";
                            }
                        } catch (Throwable th2) {
                            if (p13.g.z(r43Var, null, new d13(new m43(str)))) {
                                r43.i(r43Var);
                            }
                            throw th2;
                        }
                    }
                    if (p13.g.z(r43Var, null, new d13(new m43(str + ": " + t33Var.toString())))) {
                        r43.i(r43Var);
                    }
                    t33Var.cancel(true);
                    return;
                } catch (Throwable th3) {
                    t33Var.cancel(true);
                    throw th3;
                }
            case 25:
                tu2 tu2Var = ((na3) this.b).a.a;
                if (tu2Var != null) {
                    try {
                        tu2Var.j();
                        return;
                    } catch (RemoteException e) {
                        li3.f("Could not notify onAdFailedToLoad event.", e);
                        return;
                    }
                }
                return;
            case 26:
                tu2 tu2Var2 = ((ua3) this.b).a;
                if (tu2Var2 != null) {
                    try {
                        tu2Var2.j();
                        return;
                    } catch (RemoteException e2) {
                        li3.f("Could not notify onAdFailedToLoad event.", e2);
                        return;
                    }
                }
                return;
            default:
                fd3 fd3Var = (fd3) this.b;
                synchronized (fd3Var.c) {
                    try {
                        OnCanceledListener onCanceledListener = (OnCanceledListener) fd3Var.d;
                        if (onCanceledListener != null) {
                            onCanceledListener.onCanceled();
                        }
                    } catch (Throwable th4) {
                        throw th4;
                    }
                    break;
                }
                return;
        }
    }

    public /* synthetic */ h2(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    public /* synthetic */ h2() {
        this.a = (byte) 24;
    }
}
