package defpackage;

import android.app.Activity;
import android.net.ConnectivityManager;
import android.net.NetworkCapabilities;
import android.net.NetworkRequest;
import android.os.Build;
import androidx.room.InvalidationTracker;
import androidx.room.k;
import androidx.room.m;
import androidx.room.o;
import androidx.window.embedding.ActivityEmbeddingController;
import androidx.window.embedding.OverlayController;
import androidx.window.embedding.SplitController;
import androidx.work.Constraints;
import androidx.work.Logger;
import androidx.work.impl.constraints.ConstraintsState;
import androidx.work.impl.constraints.NetworkRequestConstraintController;
import androidx.work.impl.constraints.OnConstraintsStateChangedListener;
import androidx.work.impl.constraints.WorkConstraintsTracker;
import androidx.work.impl.constraints.WorkConstraintsTrackerKt;
import androidx.work.impl.constraints.a;
import androidx.work.impl.constraints.b;
import androidx.work.impl.constraints.c;
import androidx.work.impl.constraints.d;
import androidx.work.impl.model.WorkSpec;
import java.util.Arrays;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Set;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t2 extends b02 implements Function2 {
    public final /* synthetic */ byte e;
    public boolean f;
    public Object g;
    public final /* synthetic */ Object h;
    public final /* synthetic */ Object i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public t2(WorkConstraintsTracker workConstraintsTracker, WorkSpec workSpec, OnConstraintsStateChangedListener onConstraintsStateChangedListener, Continuation continuation) {
        super(2, continuation);
        this.e = (byte) 9;
        this.g = workConstraintsTracker;
        this.h = workSpec;
        this.i = onConstraintsStateChangedListener;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        byte b = this.e;
        Object obj2 = this.i;
        Object obj3 = this.h;
        switch (b) {
            case 0:
                t2 t2Var = new t2(obj3, obj2, continuation, (byte) 0);
                t2Var.g = obj;
                return t2Var;
            case 1:
                t2 t2Var2 = new t2(obj3, obj2, continuation, (byte) 1);
                t2Var2.g = obj;
                return t2Var2;
            case 2:
                return new t2(obj3, obj2, continuation, (byte) 2);
            case 3:
                t2 t2Var3 = new t2(obj3, obj2, continuation, (byte) 3);
                t2Var3.g = obj;
                return t2Var3;
            case 4:
                t2 t2Var4 = new t2(obj3, obj2, continuation, (byte) 4);
                t2Var4.g = obj;
                return t2Var4;
            case 5:
                return new t2(obj3, obj2, continuation, (byte) 5);
            case 6:
                t2 t2Var5 = new t2(obj3, obj2, continuation, (byte) 6);
                t2Var5.g = obj;
                return t2Var5;
            case 7:
                t2 t2Var6 = new t2(obj3, obj2, continuation, (byte) 7);
                t2Var6.g = obj;
                return t2Var6;
            case 8:
                t2 t2Var7 = new t2(obj3, obj2, continuation, (byte) 8);
                t2Var7.g = obj;
                return t2Var7;
            default:
                return new t2((WorkConstraintsTracker) this.g, (WorkSpec) obj3, (OnConstraintsStateChangedListener) obj2, continuation);
        }
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        switch (this.e) {
            case 0:
                return ((t2) e((ae1) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 1:
                return ((t2) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 2:
                return ((t2) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 3:
                return ((t2) e((ae1) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 4:
                return ((t2) e((ae1) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 5:
                return ((t2) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 6:
                return ((t2) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 7:
                return ((t2) e((ae1) obj, (Continuation) obj2)).k(w82.INSTANCE);
            case 8:
                return ((t2) e((ae1) obj, (Continuation) obj2)).k(w82.INSTANCE);
            default:
                return ((t2) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
        }
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        Set<String> set;
        Set<String> setA;
        Object weVar;
        NetworkCapabilities networkCapabilities;
        oj1 oj1Var;
        pp ppVar;
        byte b = 5;
        byte b2 = 4;
        byte b3 = 0;
        byte b4 = 1;
        switch (this.e) {
            case 0:
                ActivityEmbeddingController activityEmbeddingController = (ActivityEmbeddingController) this.h;
                qt qtVar = qt.COROUTINE_SUSPENDED;
                boolean z = this.f;
                if (!z) {
                    d72.y(obj);
                    ae1 ae1Var = (ae1) this.g;
                    r2 r2Var = new r2(ae1Var, (byte) 0);
                    activityEmbeddingController.a.q((Activity) this.i, r2Var);
                    s2 s2Var = new s2(activityEmbeddingController, r2Var, b3);
                    this.f = true;
                    if (zd1.a(ae1Var, s2Var, this) == qtVar) {
                        return qtVar;
                    }
                } else {
                    if (!z) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 1:
                CoroutineScope coroutineScope = (CoroutineScope) this.g;
                Object obj2 = qt.COROUTINE_SUSPENDED;
                boolean z2 = this.f;
                if (!z2) {
                    d72.y(obj);
                    FlowCollector flowCollector = (FlowCollector) this.h;
                    ae1 ae1VarD = ((fl) this.i).d(coroutineScope);
                    this.g = null;
                    this.f = true;
                    Object objC = gw.c(flowCollector, ae1VarD, true, this);
                    if (objC != obj2) {
                        objC = w82.INSTANCE;
                    }
                    if (objC == obj2) {
                        return obj2;
                    }
                } else {
                    if (!z2) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 2:
                m mVar = (m) this.i;
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                boolean z3 = this.f;
                if (!z3) {
                    d72.y(obj);
                    String[] strArr = (String[]) this.h;
                    Set setL = nb.L(Arrays.copyOf(strArr, strArr.length));
                    iu1 iu1Var = mVar.h;
                    this.g = setL;
                    this.f = true;
                    if (iu1Var.emit(setL, this) == qtVar2) {
                        return qtVar2;
                    }
                    set = setL;
                } else {
                    if (!z3) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    set = (Set) this.g;
                    d72.y(obj);
                }
                InvalidationTracker invalidationTracker = mVar.b;
                set.getClass();
                ReentrantLock reentrantLock = invalidationTracker.e;
                reentrantLock.lock();
                try {
                    List<o> listX = uo.X(invalidationTracker.d.values());
                    reentrantLock.unlock();
                    for (o oVar : listX) {
                        InvalidationTracker.Observer observer = oVar.a;
                        observer.getClass();
                        if (!(observer instanceof k)) {
                            String[] strArr2 = oVar.c;
                            int length = strArr2.length;
                            if (length == 0) {
                                setA = b50.INSTANCE;
                            } else if (length != 1) {
                                gt1 gt1Var = new gt1();
                                for (String str : set) {
                                    for (String str2 : strArr2) {
                                        if (bz1.r(str2, str, true)) {
                                            gt1Var.add(str2);
                                        }
                                        break;
                                    }
                                }
                                setA = gw.a(gt1Var);
                            } else if (set.isEmpty()) {
                                setA = b50.INSTANCE;
                            } else {
                                Iterator it = set.iterator();
                                while (true) {
                                    if (!it.hasNext()) {
                                        setA = b50.INSTANCE;
                                    } else if (bz1.r((String) it.next(), strArr2[0], true)) {
                                        setA = oVar.d;
                                    }
                                }
                            }
                            if (!setA.isEmpty()) {
                                oVar.a.onInvalidated(setA);
                            }
                        }
                    }
                    return w82.INSTANCE;
                } catch (Throwable th) {
                    reentrantLock.unlock();
                    throw th;
                }
            case 3:
                qt qtVar3 = qt.COROUTINE_SUSPENDED;
                boolean z4 = this.f;
                if (!z4) {
                    d72.y(obj);
                    ae1 ae1Var2 = (ae1) this.g;
                    NetworkRequest requiredNetworkRequest = ((Constraints) this.h).getRequiredNetworkRequest();
                    if (requiredNetworkRequest == null) {
                        ae1Var2.getClass();
                        ae1Var2.d.d(null, false);
                        return w82.INSTANCE;
                    }
                    kc kcVar = new kc(oh.a(ae1Var2, null, null, new c((NetworkRequestConstraintController) this.i, ae1Var2, null), 3), ae1Var2, b);
                    if (Build.VERSION.SDK_INT >= 30) {
                        d dVar = d.INSTANCE;
                        ConnectivityManager connectivityManager = ((NetworkRequestConstraintController) this.i).a;
                        dVar.getClass();
                        connectivityManager.getClass();
                        synchronized (d.a) {
                            try {
                                LinkedHashMap linkedHashMap = d.b;
                                boolean zIsEmpty = linkedHashMap.isEmpty();
                                linkedHashMap.put(kcVar, requiredNetworkRequest);
                                if (zIsEmpty) {
                                    Logger.get().debug(WorkConstraintsTrackerKt.a, "NetworkRequestConstraintController register shared callback");
                                    connectivityManager.registerDefaultNetworkCallback(dVar);
                                }
                                Logger.get().debug(WorkConstraintsTrackerKt.a, "NetworkRequestConstraintController send initial capabilities");
                                if (d.d) {
                                    networkCapabilities = d.c;
                                } else {
                                    networkCapabilities = connectivityManager.getNetworkCapabilities(connectivityManager.getActiveNetwork());
                                    d.c = networkCapabilities;
                                    d.d = true;
                                }
                                kcVar.invoke(requiredNetworkRequest.canBeSatisfiedBy(networkCapabilities) ? ConstraintsState.ConstraintsMet.INSTANCE : new ConstraintsState.ConstraintsNotMet(7));
                            } catch (Throwable th2) {
                                throw th2;
                            }
                        }
                        weVar = new he(kcVar, connectivityManager, b2);
                    } else {
                        a aVar = b.Companion;
                        ConnectivityManager connectivityManager2 = ((NetworkRequestConstraintController) this.i).a;
                        aVar.getClass();
                        connectivityManager2.getClass();
                        b bVar = new b(kcVar);
                        mj1 mj1Var = new mj1();
                        try {
                            Logger.get().debug(WorkConstraintsTrackerKt.a, "NetworkRequestConstraintController register callback");
                            connectivityManager2.registerNetworkCallback(requiredNetworkRequest, bVar);
                            mj1Var.element = true;
                        } catch (RuntimeException e) {
                            if (!e.getClass().getName().endsWith("TooManyRequestsException")) {
                                throw e;
                            }
                            Logger.get().debug(WorkConstraintsTrackerKt.a, "NetworkRequestConstraintController couldn't register callback", e);
                            kcVar.invoke(new ConstraintsState.ConstraintsNotMet(7));
                        }
                        weVar = new we(mj1Var, connectivityManager2, bVar, b4);
                    }
                    ob obVar = new ob(weVar, (byte) 8);
                    this.f = true;
                    if (zd1.a(ae1Var2, obVar, this) == qtVar3) {
                        return qtVar3;
                    }
                    break;
                } else {
                    if (!z4) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 4:
                OverlayController overlayController = (OverlayController) this.h;
                qt qtVar4 = qt.COROUTINE_SUSPENDED;
                boolean z5 = this.f;
                if (!z5) {
                    d72.y(obj);
                    ae1 ae1Var3 = (ae1) this.g;
                    r2 r2Var2 = new r2(ae1Var3, (byte) 1);
                    overlayController.a.a((String) this.i, new wa((byte) 2), r2Var2);
                    s2 s2Var2 = new s2(overlayController, r2Var2, b4);
                    this.f = true;
                    if (zd1.a(ae1Var3, s2Var2, this) == qtVar4) {
                        return qtVar4;
                    }
                } else {
                    if (!z5) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 5:
                qt qtVar5 = qt.COROUTINE_SUSPENDED;
                boolean z6 = this.f;
                if (!z6) {
                    d72.y(obj);
                    oj1 oj1Var2 = (oj1) this.h;
                    ub1 ub1Var = (ub1) this.i;
                    this.g = oj1Var2;
                    this.f = true;
                    Object objA = ub1Var.a(this);
                    if (objA == qtVar5) {
                        return qtVar5;
                    }
                    obj = objA;
                    oj1Var = oj1Var2;
                } else {
                    if (!z6) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    oj1Var = (oj1) this.g;
                    d72.y(obj);
                }
                oj1Var.element = obj;
                return w82.INSTANCE;
            case 6:
                qt qtVar6 = qt.COROUTINE_SUSPENDED;
                boolean z7 = this.f;
                if (z7) {
                    if (!z7) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    ppVar = (pp) this.g;
                    try {
                        d72.y(obj);
                    } catch (Throwable th3) {
                        th = th3;
                        obj = new rl1(th);
                    }
                    break;
                } else {
                    d72.y(obj);
                    CoroutineScope coroutineScope2 = (CoroutineScope) this.g;
                    pp ppVar2 = (pp) this.h;
                    Function2 function2 = (Function2) this.i;
                    try {
                        this.g = ppVar2;
                        this.f = true;
                        obj = function2.invoke(coroutineScope2, this);
                        if (obj == qtVar6) {
                            return qtVar6;
                        }
                        ppVar = ppVar2;
                    } catch (Throwable th4) {
                        th = th4;
                        ppVar = ppVar2;
                        obj = new rl1(th);
                    }
                }
                Throwable thA = sl1.a(obj);
                if (thA == null) {
                    ppVar.M(obj);
                } else {
                    ppVar.getClass();
                    ppVar.M(new sp(thA, false));
                }
                return w82.INSTANCE;
            case 7:
                SplitController splitController = (SplitController) this.h;
                qt qtVar7 = qt.COROUTINE_SUSPENDED;
                boolean z8 = this.f;
                if (!z8) {
                    d72.y(obj);
                    ae1 ae1Var4 = (ae1) this.g;
                    r2 r2Var3 = new r2(ae1Var4, (byte) 2);
                    splitController.a.f((Activity) this.i, new wa((byte) 2), r2Var3);
                    s2 s2Var3 = new s2(splitController, r2Var3, b2);
                    this.f = true;
                    if (zd1.a(ae1Var4, s2Var3, this) == qtVar7) {
                        return qtVar7;
                    }
                } else {
                    if (!z8) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            case 8:
                k11 k11Var = (k11) this.h;
                qt qtVar8 = qt.COROUTINE_SUSPENDED;
                boolean z9 = this.f;
                if (!z9) {
                    d72.y(obj);
                    ae1 ae1Var5 = (ae1) this.g;
                    r2 r2Var4 = new r2(ae1Var5, (byte) 3);
                    ((we2) k11Var.b).b((Activity) this.i, new wa((byte) 2), r2Var4);
                    s2 s2Var4 = new s2(k11Var, r2Var4, b);
                    this.f = true;
                    if (zd1.a(ae1Var5, s2Var4, this) == qtVar8) {
                        return qtVar8;
                    }
                } else {
                    if (!z9) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
            default:
                WorkSpec workSpec = (WorkSpec) this.h;
                qt qtVar9 = qt.COROUTINE_SUSPENDED;
                boolean z10 = this.f;
                if (!z10) {
                    d72.y(obj);
                    Flow<ConstraintsState> flowTrack = ((WorkConstraintsTracker) this.g).track(workSpec);
                    na0 na0Var = new na0((OnConstraintsStateChangedListener) this.i, workSpec, b2);
                    this.f = true;
                    if (flowTrack.collect(na0Var, this) == qtVar9) {
                        return qtVar9;
                    }
                } else {
                    if (!z10) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj);
                }
                return w82.INSTANCE;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ t2(Object obj, Object obj2, Continuation continuation, byte b) {
        super(2, continuation);
        this.e = b;
        this.h = obj;
        this.i = obj2;
    }
}
