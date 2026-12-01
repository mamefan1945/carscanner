package defpackage;

import android.app.Application;
import android.graphics.Typeface;
import android.os.IBinder;
import android.os.IInterface;
import android.util.Log;
import android.view.View;
import android.view.ViewPropertyAnimator;
import androidx.appcompat.widget.ScrollingTabContainerView;
import androidx.appcompat.widget.a;
import androidx.core.view.ViewCompat;
import androidx.recyclerview.widget.RecyclerView;
import androidx.recyclerview.widget.h;
import androidx.recyclerview.widget.i;
import androidx.recyclerview.widget.j;
import androidx.recyclerview.widget.l;
import androidx.work.Logger;
import androidx.work.impl.background.greedy.DelayedWorkTracker;
import androidx.work.impl.constraints.WorkConstraintsTrackerKt;
import androidx.work.impl.foreground.SystemForegroundDispatcher;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecKt;
import androidx.work.impl.utils.SerialExecutorImpl;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.e;
import com.android.billingclient.api.f;
import com.bumptech.glide.load.resource.bitmap.HardwareConfigState;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.Result;
import com.google.android.gms.common.api.ResultTransform;
import com.google.android.gms.common.api.Scope;
import com.google.android.gms.common.api.internal.BasePendingResult;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.zacs;
import com.google.android.gms.common.internal.IAccountAccessor;
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.SuccessContinuation;
import com.google.android.gms.tasks.Task;
import com.google.android.material.behavior.SwipeDismissBehavior;
import java.lang.ref.WeakReference;
import java.lang.reflect.Method;
import java.util.ArrayList;
import java.util.Set;
import java.util.concurrent.CancellationException;
import java.util.concurrent.ExecutionException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w23 implements Runnable {
    public final /* synthetic */ byte a;
    public Object b;
    public final Object c;

    public w23(SwipeDismissBehavior swipeDismissBehavior, View view, boolean z) {
        this.a = (byte) 15;
        this.c = swipeDismissBehavior;
        this.b = view;
    }

    private final void a() {
        synchronized (((mt0) this.c).c) {
            try {
                Object objApply = ((mt0) this.c).d.apply(this.b);
                mt0 mt0Var = (mt0) this.c;
                Object obj = mt0Var.a;
                if (obj == null && objApply != null) {
                    mt0Var.a = objApply;
                    mt0Var.e.postValue(objApply);
                } else if (obj != null && !obj.equals(objApply)) {
                    mt0 mt0Var2 = (mt0) this.c;
                    mt0Var2.a = objApply;
                    mt0Var2.e.postValue(objApply);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    private final void b() {
        try {
            ((Runnable) this.c).run();
            synchronized (((SerialExecutorImpl) this.b).d) {
                ((SerialExecutorImpl) this.b).a();
            }
        } catch (Throwable th) {
            synchronized (((SerialExecutorImpl) this.b).d) {
                ((SerialExecutorImpl) this.b).a();
                throw th;
            }
        }
    }

    private final void c() {
        WorkSpec workSpecD = ((SystemForegroundDispatcher) this.c).a.f.d((String) this.b);
        if (workSpecD == null || !workSpecD.hasConstraints()) {
            return;
        }
        synchronized (((SystemForegroundDispatcher) this.c).c) {
            ((SystemForegroundDispatcher) this.c).f.put(WorkSpecKt.generationalId(workSpecD), workSpecD);
            SystemForegroundDispatcher systemForegroundDispatcher = (SystemForegroundDispatcher) this.c;
            ((SystemForegroundDispatcher) this.c).g.put(WorkSpecKt.generationalId(workSpecD), WorkConstraintsTrackerKt.listen(systemForegroundDispatcher.h, workSpecD, systemForegroundDispatcher.b.getTaskCoroutineDispatcher(), (SystemForegroundDispatcher) this.c));
        }
    }

    private final void d() {
        fd3 fd3Var = (fd3) this.c;
        synchronized (fd3Var.c) {
            try {
                OnCompleteListener onCompleteListener = (OnCompleteListener) fd3Var.d;
                if (onCompleteListener != null) {
                    onCompleteListener.onComplete((Task) this.b);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    private final void e() {
        fd3 fd3Var = (fd3) this.c;
        synchronized (fd3Var.c) {
            try {
                OnFailureListener onFailureListener = (OnFailureListener) fd3Var.d;
                if (onFailureListener != null) {
                    Exception exception = ((Task) this.b).getException();
                    e03.g(exception);
                    onFailureListener.onFailure(exception);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    private final void f() {
        fd3 fd3Var = (fd3) this.c;
        synchronized (fd3Var.c) {
            try {
                OnSuccessListener onSuccessListener = (OnSuccessListener) fd3Var.d;
                if (onSuccessListener != null) {
                    onSuccessListener.onSuccess(((Task) this.b).getResult());
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // java.lang.Runnable
    public final void run() {
        Throwable thC;
        GoogleApiClient googleApiClient;
        IAccountAccessor ol3Var = null;
        int i = 0;
        switch (this.a) {
            case 0:
                m03 m03Var = (m03) this.c;
                t33 t33Var = (t33) this.b;
                if ((t33Var instanceof p13) && (thC = ((p13) t33Var).c()) != null) {
                    m03Var.a(thC);
                    return;
                }
                try {
                    if (!t33Var.isDone()) {
                        throw new IllegalStateException(pl0.P("Future was expected to be done: %s", t33Var));
                    }
                    while (true) {
                        try {
                            Object obj = t33Var.get();
                            if (i != 0) {
                                Thread.currentThread().interrupt();
                            }
                            Integer num = (Integer) obj;
                            int iIntValue = num.intValue();
                            e eVar = m03Var.c;
                            if (iIntValue <= 0) {
                                m03Var.b.run();
                                return;
                            }
                            byte b = m03Var.d;
                            BillingResult billingResultA = f.a(num.intValue(), "Billing override value was set by a license tester.");
                            eVar.Q(b, billingResultA, he3.LICENSE_TESTER_BILLING_OVERRIDE);
                            m03Var.a.accept(billingResultA);
                            return;
                        } catch (InterruptedException unused) {
                            i = 1;
                        } catch (Throwable th) {
                            if (i != 0) {
                                Thread.currentThread().interrupt();
                            }
                            throw th;
                        }
                    }
                } catch (ExecutionException e) {
                    m03Var.a(e.getCause());
                    return;
                } catch (Throwable th2) {
                    m03Var.a(th2);
                    return;
                }
                break;
            case 1:
                Object obj2 = this.c;
                Object obj3 = this.b;
                try {
                    Method method = b3.performStopActivity3ParamsMethod;
                    if (method != null) {
                        method.invoke(obj3, obj2, Boolean.FALSE, "AppCompat recreation");
                    } else {
                        b3.performStopActivity2ParamsMethod.invoke(obj3, obj2, Boolean.FALSE);
                    }
                    return;
                } catch (RuntimeException e2) {
                    if (e2.getClass() == RuntimeException.class && e2.getMessage() != null && e2.getMessage().startsWith("Unable to stop")) {
                        throw e2;
                    }
                    return;
                } catch (Throwable th3) {
                    Log.e("ActivityRecreator", "Exception while invoking performStopActivity", th3);
                    return;
                }
            case 2:
                v1 v1Var = (v1) this.b;
                a aVar = (a) this.c;
                if (((androidx.appcompat.view.menu.a) aVar).mMenu != null) {
                    ((androidx.appcompat.view.menu.a) aVar).mMenu.changeMenuMode();
                }
                View view = (View) ((androidx.appcompat.view.menu.a) aVar).mMenuView;
                if (view != null && view.getWindowToken() != null) {
                    if (v1Var.b()) {
                        aVar.o = v1Var;
                    } else if (v1Var.e != null) {
                        v1Var.d(0, 0, false, false);
                        aVar.o = v1Var;
                    }
                }
                aVar.q = null;
                return;
            case 3:
                ((a3) this.b).a = this.c;
                return;
            case 4:
                ((Application) this.b).unregisterActivityLifecycleCallbacks((a3) this.c);
                return;
            case 5:
                f72 f72Var = (f72) this.b;
                Typeface typeface = (Typeface) this.c;
                ml1 ml1Var = f72Var.a;
                if (ml1Var != null) {
                    ml1Var.c(typeface);
                    return;
                }
                return;
            case 6:
                l lVar = (l) this.c;
                ArrayList arrayList = (ArrayList) this.b;
                int size = arrayList.size();
                while (i < size) {
                    Object obj4 = arrayList.get(i);
                    i++;
                    j jVar = (j) obj4;
                    ArrayList arrayList2 = lVar.r;
                    RecyclerView.ViewHolder viewHolder = jVar.oldHolder;
                    View view2 = viewHolder == null ? null : viewHolder.itemView;
                    RecyclerView.ViewHolder viewHolder2 = jVar.newHolder;
                    View view3 = viewHolder2 != null ? viewHolder2.itemView : null;
                    if (view2 != null) {
                        ViewPropertyAnimator duration = view2.animate().setDuration(lVar.getChangeDuration());
                        arrayList2.add(jVar.oldHolder);
                        duration.translationX(jVar.toX - jVar.fromX);
                        duration.translationY(jVar.toY - jVar.fromY);
                        duration.alpha(qf.HUE_RED).setListener(new h(lVar, jVar, duration, view2)).start();
                    }
                    if (view3 != null) {
                        ViewPropertyAnimator viewPropertyAnimatorAnimate = view3.animate();
                        arrayList2.add(jVar.newHolder);
                        viewPropertyAnimatorAnimate.translationX(qf.HUE_RED).translationY(qf.HUE_RED).setDuration(lVar.getChangeDuration()).alpha(1.0f).setListener(new i(lVar, jVar, viewPropertyAnimatorAnimate, view3)).start();
                    }
                }
                arrayList.clear();
                lVar.n.remove(arrayList);
                return;
            case 7:
                Logger logger = Logger.get();
                String str = DelayedWorkTracker.e;
                StringBuilder sb = new StringBuilder("Scheduling work ");
                WorkSpec workSpec = (WorkSpec) this.b;
                sb.append(workSpec.id);
                logger.debug(str, sb.toString());
                ((DelayedWorkTracker) this.c).a.schedule(workSpec);
                return;
            case 8:
                HardwareConfigState.getInstance().unblockHardwareBitmaps();
                ((k90) this.c).b.b = true;
                ((k90) this.c).a.getViewTreeObserver().removeOnDrawListener((k90) this.b);
                ((k90) this.c).b.a.clear();
                return;
            case 9:
                break;
            case 10:
                a();
                return;
            case 11:
                ((sb0) this.b).accept(this.c);
                return;
            case 12:
                ((gj) this.c).f((g70) this.b, w82.INSTANCE);
                return;
            case 13:
                View view4 = (View) this.b;
                int left = view4.getLeft();
                ScrollingTabContainerView scrollingTabContainerView = (ScrollingTabContainerView) this.c;
                scrollingTabContainerView.smoothScrollTo(left - ((scrollingTabContainerView.getWidth() - view4.getWidth()) / 2), 0);
                scrollingTabContainerView.a = null;
                return;
            case 14:
                b();
                return;
            case 15:
                ub2 ub2Var = ((SwipeDismissBehavior) this.c).a;
                if (ub2Var == null || !ub2Var.h()) {
                    return;
                }
                ViewCompat.postOnAnimation((View) this.b, this);
                return;
            case 16:
                c();
                return;
            case 17:
                ListenerHolder listenerHolder = (ListenerHolder) this.b;
                ListenerHolder.Notifier notifier = (ListenerHolder.Notifier) this.c;
                ListenerHolder.ListenerKey listenerKey = listenerHolder.b;
                if (listenerKey == null) {
                    notifier.onNotifyListenerFailed();
                    return;
                }
                try {
                    notifier.notifyListener(listenerKey.a);
                    return;
                } catch (RuntimeException e3) {
                    notifier.onNotifyListenerFailed();
                    throw e3;
                }
            case 18:
                bk2 bk2Var = (bk2) this.c;
                vk2 vk2Var = (vk2) this.b;
                ConnectionResult connectionResult = vk2Var.b;
                if (connectionResult.isSuccess()) {
                    fl2 fl2Var = vk2Var.c;
                    e03.g(fl2Var);
                    ConnectionResult connectionResult2 = fl2Var.c;
                    if (!connectionResult2.isSuccess()) {
                        Log.wtf("SignInCoordinator", "Sign-in succeeded with resolve account failure: ".concat(String.valueOf(connectionResult2)), new Exception());
                        bk2Var.h.a(connectionResult2);
                        ((ne) bk2Var.g).disconnect();
                        return;
                    }
                    pj2 pj2Var = bk2Var.h;
                    IBinder iBinder = fl2Var.b;
                    if (iBinder != null) {
                        int i2 = g1.b;
                        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.common.internal.IAccountAccessor");
                        ol3Var = iInterfaceQueryLocalInterface instanceof IAccountAccessor ? (IAccountAccessor) iInterfaceQueryLocalInterface : new ol3(iBinder, "com.google.android.gms.common.internal.IAccountAccessor", (byte) 1);
                    }
                    Set<Scope> set = bk2Var.e;
                    pj2Var.getClass();
                    if (ol3Var == null || set == null) {
                        Log.wtf("GoogleApiManager", "Received null response from onSignInSuccess", new Exception());
                        pj2Var.a(new ConnectionResult(4));
                    } else {
                        pj2Var.c = ol3Var;
                        pj2Var.d = set;
                        if (pj2Var.e) {
                            pj2Var.a.getRemoteService(ol3Var, set);
                        }
                    }
                } else {
                    bk2Var.h.a(connectionResult);
                }
                ((ne) bk2Var.g).disconnect();
                return;
            case 19:
                zacs zacsVar = (zacs) this.c;
                ck2 ck2Var = zacsVar.h;
                WeakReference weakReference = zacsVar.g;
                try {
                    try {
                        t4 t4Var = BasePendingResult.n;
                        t4Var.set(Boolean.TRUE);
                        ResultTransform resultTransform = zacsVar.a;
                        e03.g(resultTransform);
                        ck2Var.sendMessage(ck2Var.obtainMessage(0, resultTransform.onSuccess((Result) this.b)));
                        t4Var.set(Boolean.FALSE);
                        googleApiClient = (GoogleApiClient) weakReference.get();
                        if (googleApiClient != null) {
                            googleApiClient.zap(zacsVar);
                        }
                    } catch (RuntimeException e4) {
                        ck2Var.sendMessage(ck2Var.obtainMessage(1, e4));
                        BasePendingResult.n.set(Boolean.FALSE);
                        googleApiClient = (GoogleApiClient) weakReference.get();
                        if (googleApiClient != null) {
                        }
                    }
                    return;
                } catch (Throwable th4) {
                    BasePendingResult.n.set(Boolean.FALSE);
                    GoogleApiClient googleApiClient2 = (GoogleApiClient) weakReference.get();
                    if (googleApiClient2 != null) {
                        googleApiClient2.zap(zacsVar);
                    }
                    throw th4;
                }
            case 20:
                Task task = (Task) this.b;
                boolean zIsCanceled = task.isCanceled();
                a43 a43Var = (a43) this.c;
                rm3 rm3Var = a43Var.d;
                if (zIsCanceled) {
                    rm3Var.c();
                    return;
                }
                try {
                    rm3Var.a(a43Var.c.then(task));
                    return;
                } catch (wn1 e5) {
                    if (e5.getCause() instanceof Exception) {
                        rm3Var.b((Exception) e5.getCause());
                        return;
                    } else {
                        rm3Var.b(e5);
                        return;
                    }
                } catch (Exception e6) {
                    rm3Var.b(e6);
                    return;
                }
            case 21:
                a43 a43Var2 = (a43) this.c;
                rm3 rm3Var2 = a43Var2.d;
                try {
                    Task task2 = (Task) a43Var2.c.then((Task) this.b);
                    if (task2 == null) {
                        rm3Var2.b(new NullPointerException("Continuation returned null"));
                        return;
                    }
                    g8 g8Var = c12.a;
                    task2.addOnSuccessListener(g8Var, a43Var2);
                    task2.addOnFailureListener(g8Var, a43Var2);
                    task2.addOnCanceledListener(g8Var, a43Var2);
                    return;
                } catch (wn1 e7) {
                    if (e7.getCause() instanceof Exception) {
                        rm3Var2.b((Exception) e7.getCause());
                        return;
                    } else {
                        rm3Var2.b(e7);
                        return;
                    }
                } catch (Exception e8) {
                    rm3Var2.b(e8);
                    return;
                }
            case 22:
                d();
                return;
            case 23:
                e();
                return;
            case 24:
                f();
                return;
            default:
                fd3 fd3Var = (fd3) this.c;
                rm3 rm3Var3 = (rm3) fd3Var.d;
                try {
                    Task taskThen = ((SuccessContinuation) fd3Var.c).then(((Task) this.b).getResult());
                    if (taskThen == null) {
                        rm3Var3.b(new NullPointerException("Continuation returned null"));
                        return;
                    }
                    g8 g8Var2 = c12.a;
                    taskThen.addOnSuccessListener(g8Var2, fd3Var);
                    taskThen.addOnFailureListener(g8Var2, fd3Var);
                    taskThen.addOnCanceledListener(g8Var2, fd3Var);
                    return;
                } catch (CancellationException unused2) {
                    fd3Var.onCanceled();
                    return;
                } catch (wn1 e9) {
                    if (e9.getCause() instanceof Exception) {
                        fd3Var.onFailure((Exception) e9.getCause());
                        return;
                    } else {
                        rm3Var3.b(e9);
                        return;
                    }
                } catch (Exception e10) {
                    rm3Var3.b(e10);
                    return;
                }
        }
        while (true) {
            try {
                ((Runnable) this.b).run();
            } catch (Throwable th5) {
                et.a(th5, kotlin.coroutines.h.INSTANCE);
            }
            try {
                Runnable runnableI = ((as0) this.c).I();
                if (runnableI == null) {
                    return;
                }
                this.b = runnableI;
                i++;
                if (i >= 16) {
                    as0 as0Var = (as0) this.c;
                    if (pz.c(as0Var.c, as0Var)) {
                        as0 as0Var2 = (as0) this.c;
                        pz.b(as0Var2.c, as0Var2, this);
                        return;
                    }
                }
            } catch (Throwable th6) {
                as0 as0Var3 = (as0) this.c;
                synchronized (as0Var3.f) {
                    as0.g.decrementAndGet(as0Var3);
                    throw th6;
                }
            }
        }
    }

    public String toString() {
        switch (this.a) {
            case 0:
                ao aoVar = new ao(w23.class.getSimpleName());
                m03 m03Var = (m03) this.c;
                g9 g9Var = new g9((byte) 23, false);
                ((g9) aoVar.d).c = g9Var;
                aoVar.d = g9Var;
                g9Var.b = m03Var;
                return aoVar.toString();
            default:
                return super.toString();
        }
    }

    public /* synthetic */ w23(Object obj, Object obj2, byte b, boolean z) {
        this.a = b;
        this.c = obj;
        this.b = obj2;
    }

    public /* synthetic */ w23(Object obj, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
    }
}
