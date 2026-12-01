package defpackage;

import android.app.Activity;
import android.app.Application;
import android.os.Build;
import android.os.Handler;
import android.os.SystemClock;
import android.util.Log;
import android.view.View;
import androidx.activity.ComponentDialog;
import androidx.activity.FullyDrawnReporter;
import androidx.car.app.CarAppService;
import androidx.car.app.CarContext;
import androidx.car.app.ScreenManager;
import androidx.constraintlayout.helper.widget.Carousel;
import androidx.constraintlayout.motion.widget.MotionLayout;
import androidx.drawerlayout.widget.DrawerLayout;
import androidx.drawerlayout.widget.c;
import androidx.dynamicanimation.animation.AnimationHandler;
import androidx.emoji2.text.d;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.g;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleRegistry;
import androidx.lifecycle.ProcessLifecycleOwner;
import androidx.room.v;
import androidx.window.area.WindowAreaPresentationSessionCallback;
import androidx.window.area.WindowAreaSessionCallback;
import com.google.android.datatransport.runtime.scheduling.jobscheduling.WorkInitializer;
import com.google.android.material.carousel.CarouselLayoutManager;
import com.google.android.material.sidesheet.SideSheetBehavior;
import com.google.android.material.timepicker.MaterialTimePicker;
import java.lang.reflect.Method;
import java.util.ArrayList;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class k2 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ k2(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // java.lang.Runnable
    public final void run() {
        Object obj;
        View viewFindDrawerWithGravity;
        int width;
        byte b = this.a;
        byte b2 = 3;
        byte b3 = 4;
        Continuation continuation = null;
        byte b4 = 0;
        int i = 0;
        Object obj2 = this.b;
        switch (b) {
            case 0:
                Activity activity = (Activity) obj2;
                if (activity.isFinishing()) {
                    return;
                }
                Handler handler = b3.a;
                int i2 = Build.VERSION.SDK_INT;
                if (i2 >= 28) {
                    activity.recreate();
                    return;
                }
                if (((i2 != 26 && i2 != 27) || b3.requestRelaunchActivityMethod != null) && (b3.performStopActivity2ParamsMethod != null || b3.performStopActivity3ParamsMethod != null)) {
                    try {
                        Object obj3 = b3.tokenField.get(activity);
                        if (obj3 != null && (obj = b3.mainThreadField.get(activity)) != null) {
                            Application application = activity.getApplication();
                            a3 a3Var = new a3(activity);
                            application.registerActivityLifecycleCallbacks(a3Var);
                            handler.post(new w23(a3Var, obj3, b2));
                            try {
                                if (i2 == 26 || i2 == 27) {
                                    Method method = b3.requestRelaunchActivityMethod;
                                    Boolean bool = Boolean.FALSE;
                                    method.invoke(obj, obj3, null, null, 0, bool, null, null, bool, bool);
                                } else {
                                    activity.recreate();
                                }
                                handler.post(new w23(application, a3Var, b3));
                                return;
                            } catch (Throwable th) {
                                handler.post(new w23(application, a3Var, b3));
                                throw th;
                            }
                        }
                    } catch (Throwable unused) {
                    }
                }
                activity.recreate();
                return;
            case 1:
                ThreadLocal threadLocal = AnimationHandler.g;
                AnimationHandler animationHandler = (AnimationHandler) ((AnimationHandler) obj2).c.b;
                long jUptimeMillis = SystemClock.uptimeMillis();
                ArrayList arrayList = animationHandler.b;
                long jUptimeMillis2 = SystemClock.uptimeMillis();
                for (int i3 = 0; i3 < arrayList.size(); i3++) {
                    h7 h7Var = (h7) arrayList.get(i3);
                    if (h7Var != null) {
                        qv1 qv1Var = animationHandler.a;
                        Long l = (Long) qv1Var.get(h7Var);
                        if (l == null) {
                            h7Var.doAnimationFrame(jUptimeMillis);
                        } else if (l.longValue() < jUptimeMillis2) {
                            qv1Var.remove(h7Var);
                            h7Var.doAnimationFrame(jUptimeMillis);
                        }
                    }
                }
                if (animationHandler.f) {
                    for (int size = arrayList.size() - 1; size >= 0; size--) {
                        if (arrayList.get(size) == null) {
                            arrayList.remove(size);
                        }
                    }
                    if (arrayList.size() == 0 && Build.VERSION.SDK_INT >= 33) {
                        animationHandler.mDurationScaleChangeListener.unregister();
                    }
                    animationHandler.f = false;
                }
                if (arrayList.size() > 0) {
                    animationHandler.e.l(animationHandler.d);
                    return;
                }
                return;
            case 2:
                String str = CarAppService.SERVICE_INTERFACE;
                ((CarAppService) obj2).a();
                return;
            case 3:
                String str2 = CarContext.APP_SERVICE;
                ((ScreenManager) ((CarContext) obj2).getCarService(ScreenManager.class)).pop();
                return;
            case 4:
                Carousel carousel = (Carousel) obj2;
                int i4 = Carousel.TOUCH_UP_IMMEDIATE_STOP;
                carousel.i.setTransitionDuration(carousel.v);
                int i5 = carousel.u;
                int i6 = carousel.h;
                MotionLayout motionLayout = carousel.i;
                if (i5 < i6) {
                    motionLayout.transitionToState(carousel.n, carousel.v);
                    return;
                } else {
                    motionLayout.transitionToState(carousel.o, carousel.v);
                    return;
                }
            case 5:
                ((CarouselLayoutManager) obj2).requestLayout();
                return;
            case 6:
                ((sn) obj2).s(true);
                return;
            case 7:
                fq fqVar = (fq) obj2;
                Runnable runnable = fqVar.b;
                if (runnable != null) {
                    runnable.run();
                    fqVar.b = null;
                    return;
                }
                return;
            case 8:
                ComponentDialog.a((ComponentDialog) obj2);
                return;
            case 9:
                Function0 function0 = (Function0) ((oj1) obj2).element;
                if (function0 != null) {
                    function0.invoke();
                    return;
                }
                return;
            case 10:
                wd0.c((ArrayList) obj2, 4);
                return;
            case 11:
                g gVar = (g) obj2;
                if (FragmentManager.isLoggingEnabled(2)) {
                    Log.v(FragmentManager.TAG, "Transition for all operations has completed");
                }
                ArrayList arrayList2 = gVar.c;
                int size2 = arrayList2.size();
                while (b4 < size2) {
                    ((px) arrayList2.get(b4)).a.c(gVar);
                    b4++;
                }
                return;
            case 12:
                ((DrawerLayout) obj2).closeDrawers();
                return;
            case 13:
                c cVar = (c) obj2;
                DrawerLayout drawerLayout = cVar.k;
                int i7 = cVar.i.o;
                byte b5 = cVar.h;
                boolean z = b5 == 3;
                if (z) {
                    viewFindDrawerWithGravity = drawerLayout.findDrawerWithGravity(3);
                    width = (viewFindDrawerWithGravity != null ? -viewFindDrawerWithGravity.getWidth() : 0) + i7;
                } else {
                    viewFindDrawerWithGravity = drawerLayout.findDrawerWithGravity(5);
                    width = drawerLayout.getWidth() - i7;
                }
                if (viewFindDrawerWithGravity != null) {
                    if (((!z || viewFindDrawerWithGravity.getLeft() >= width) && (z || viewFindDrawerWithGravity.getLeft() <= width)) || drawerLayout.getDrawerLockMode(viewFindDrawerWithGravity) != 0) {
                        return;
                    }
                    DrawerLayout.LayoutParams layoutParams = (DrawerLayout.LayoutParams) viewFindDrawerWithGravity.getLayoutParams();
                    cVar.i.t(viewFindDrawerWithGravity, width, viewFindDrawerWithGravity.getTop());
                    layoutParams.b = true;
                    drawerLayout.invalidate();
                    View viewFindDrawerWithGravity2 = drawerLayout.findDrawerWithGravity(b5 != 3 ? 3 : 5);
                    if (viewFindDrawerWithGravity2 != null) {
                        drawerLayout.closeDrawer(viewFindDrawerWithGravity2);
                    }
                    drawerLayout.cancelChildViewTouch();
                    return;
                }
                return;
            case 14:
                o10 o10Var = (o10) obj2;
                boolean zIsPopupShowing = o10Var.h.isPopupShowing();
                o10Var.s(zIsPopupShowing);
                o10Var.m = zIsPopupShowing;
                return;
            case 15:
                ((d) obj2).a.onInitialized();
                return;
            case 16:
                ArrayList arrayList3 = ((FragmentManager) obj2).o;
                int size3 = arrayList3.size();
                while (i < size3) {
                    Object obj4 = arrayList3.get(i);
                    i++;
                    ((FragmentManager.OnBackStackChangedListener) obj4).onBackStackChangeCancelled();
                }
                return;
            case 17:
                FullyDrawnReporter fullyDrawnReporter = (FullyDrawnReporter) obj2;
                synchronized (fullyDrawnReporter.c) {
                    fullyDrawnReporter.e = false;
                    if (fullyDrawnReporter.d == 0 && !fullyDrawnReporter.f) {
                        fullyDrawnReporter.b.invoke();
                        fullyDrawnReporter.fullyDrawnReported();
                    }
                    break;
                }
                return;
            case 18:
                fn0 fn0Var = (fn0) obj2;
                if (fn0Var != null) {
                    int i8 = dn0.a;
                    fn0Var.c(null);
                    return;
                }
                return;
            case 19:
                n22 n22Var = ((MaterialTimePicker) obj2).i;
                if (n22Var instanceof com.google.android.material.timepicker.g) {
                    ((com.google.android.material.timepicker.g) n22Var).a();
                    return;
                }
                return;
            case 20:
                ((jw0) obj2).a(true);
                return;
            case 21:
                ProcessLifecycleOwner processLifecycleOwner = (ProcessLifecycleOwner) obj2;
                LifecycleRegistry lifecycleRegistry = processLifecycleOwner.f;
                if (processLifecycleOwner.b == 0) {
                    processLifecycleOwner.c = true;
                    lifecycleRegistry.handleLifecycleEvent(Lifecycle.Event.ON_PAUSE);
                }
                if (processLifecycleOwner.a == 0 && processLifecycleOwner.c) {
                    lifecycleRegistry.handleLifecycleEvent(Lifecycle.Event.ON_STOP);
                    processLifecycleOwner.d = true;
                    return;
                }
                return;
            case 22:
                ((oi1) obj2).c();
                return;
            case 23:
                v vVar = (v) obj2;
                boolean zHasActiveObservers = vVar.hasActiveObservers();
                if (vVar.p.compareAndSet(false, true) && zHasActiveObservers) {
                    oh.a(vVar.l.getCoroutineScope(), vVar.s, null, new pm1(vVar, continuation, b4), 2);
                    return;
                }
                return;
            case 24:
                rg rgVar = (rg) obj2;
                rgVar.c = false;
                SideSheetBehavior sideSheetBehavior = (SideSheetBehavior) rgVar.e;
                ub2 ub2Var = sideSheetBehavior.i;
                if (ub2Var != null && ub2Var.h()) {
                    rgVar.a(rgVar.b);
                    return;
                } else {
                    if (sideSheetBehavior.h == 2) {
                        sideSheetBehavior.a(rgVar.b);
                        return;
                    }
                    return;
                }
            case 25:
                new IllegalArgumentException("Invalid WindowAreaInfo token");
                ((WindowAreaPresentationSessionCallback) obj2).b();
                return;
            case 26:
                new IllegalArgumentException("Invalid WindowAreaInfo token");
                ((WindowAreaSessionCallback) obj2).b();
                return;
            default:
                WorkInitializer workInitializer = (WorkInitializer) obj2;
                workInitializer.d.runCriticalSection(new o2(workInitializer, (byte) 20));
                return;
        }
    }
}
