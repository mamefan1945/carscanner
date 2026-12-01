package androidx.room;

import android.content.Intent;
import androidx.room.coroutines.RunBlockingUninterruptible_androidKt;
import defpackage.b02;
import defpackage.ch;
import defpackage.ec;
import defpackage.g9;
import defpackage.k52;
import defpackage.kl;
import defpackage.om1;
import defpackage.pa0;
import defpackage.pb;
import defpackage.pm0;
import defpackage.qm0;
import defpackage.qt;
import defpackage.ra0;
import defpackage.rm0;
import defpackage.s52;
import defpackage.w82;
import defpackage.wv0;
import defpackage.xr;
import defpackage.z40;
import defpackage.z91;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class InvalidationTracker {
    public static final Companion Companion = new Companion(0);
    public final RoomDatabase a;
    public final String[] b;
    public final s52 c;
    public final LinkedHashMap d;
    public final ReentrantLock e;
    public ec f;
    public final pm0 g;
    public final pm0 h;
    public final g9 i;
    public Intent j;
    public m k;
    public final Object l;

    public InvalidationTracker(RoomDatabase roomDatabase, Map<String, String> map, Map<String, Set<String>> map2, String... strArr) {
        roomDatabase.getClass();
        map.getClass();
        map2.getClass();
        strArr.getClass();
        this.a = roomDatabase;
        this.b = strArr;
        s52 s52Var = new s52(roomDatabase, map, map2, strArr, roomDatabase.m, new qm0(1, this, InvalidationTracker.class, "notifyInvalidatedObservers", "notifyInvalidatedObservers(Ljava/util/Set;)V", 0, (byte) 0));
        this.c = s52Var;
        this.d = new LinkedHashMap();
        this.e = new ReentrantLock();
        this.g = new pm0(this, (byte) 0);
        this.h = new pm0(this, (byte) 1);
        this.i = new g9(roomDatabase);
        this.l = new Object();
        s52Var.k = new pm0(this, (byte) 2);
    }

    public final boolean a(Observer observer) {
        LinkedHashMap linkedHashMap = this.d;
        String[] strArr = observer.a;
        s52 s52Var = this.c;
        z91 z91VarH = s52Var.h(strArr);
        String[] strArr2 = (String[]) z91VarH.a;
        int[] iArr = (int[]) z91VarH.b;
        o oVar = new o(observer, iArr, strArr2);
        ReentrantLock reentrantLock = this.e;
        reentrantLock.lock();
        try {
            o oVar2 = linkedHashMap.containsKey(observer) ? (o) wv0.A(linkedHashMap, observer) : (o) linkedHashMap.put(observer, oVar);
            reentrantLock.unlock();
            return oVar2 == null && s52Var.h.a(iArr);
        } catch (Throwable th) {
            reentrantLock.unlock();
            throw th;
        }
    }

    public void addObserver(Observer observer) {
        observer.getClass();
        if (a(observer)) {
            RunBlockingUninterruptible_androidKt.a(new h(this, null));
        }
    }

    public void addWeakObserver(Observer observer) {
        observer.getClass();
        addObserver(new y(this, observer));
    }

    public final om1 b(String[] strArr, boolean z, Function1 function1) {
        this.c.h(strArr);
        g9 g9Var = this.i;
        g9Var.getClass();
        return new om1((RoomDatabase) g9Var.b, g9Var, z, strArr, function1);
    }

    public final Object c(b02 b02Var) {
        Object objG = this.c.g(b02Var);
        return objG == qt.COROUTINE_SUSPENDED ? objG : w82.INSTANCE;
    }

    public final Flow<Set<String>> createFlow(String[] strArr, boolean z) {
        strArr.getClass();
        s52 s52Var = this.c;
        z91 z91VarH = s52Var.h(strArr);
        String[] strArr2 = (String[]) z91VarH.a;
        int[] iArr = (int[]) z91VarH.b;
        strArr2.getClass();
        iArr.getClass();
        xr xrVar = new xr(new k52(s52Var, iArr, z, strArr2, null), (byte) 2);
        m mVar = this.k;
        pa0 pa0Var = mVar != null ? new pa0(mVar.h, strArr2, (byte) 3) : null;
        if (pa0Var == null) {
            return xrVar;
        }
        Flow[] flowArr = {xrVar, pa0Var};
        int i = ra0.a;
        return new kl(new pb(flowArr, (byte) 0), kotlin.coroutines.h.INSTANCE, -2, ch.SUSPEND);
    }

    public final Object refresh(String[] strArr, Continuation<? super Boolean> continuation) {
        return this.c.c(strArr, this.g, this.h, continuation);
    }

    public final void refreshAsync() {
        this.c.d(this.g, this.h);
    }

    public void refreshVersionsAsync() {
        this.c.d(this.g, this.h);
    }

    public void refreshVersionsSync() {
        RunBlockingUninterruptible_androidKt.a(new rm0(this, null, (byte) 0));
    }

    public void removeObserver(Observer observer) {
        observer.getClass();
        ReentrantLock reentrantLock = this.e;
        reentrantLock.lock();
        try {
            o oVar = (o) this.d.remove(observer);
            reentrantLock.unlock();
            if (oVar != null) {
                int[] iArr = oVar.b;
                s52 s52Var = this.c;
                s52Var.getClass();
                iArr.getClass();
                if (s52Var.h.b(iArr)) {
                    RunBlockingUninterruptible_androidKt.a(new i(this, null));
                }
            }
        } catch (Throwable th) {
            reentrantLock.unlock();
            throw th;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class Observer {
        public final String[] a;

        public Observer(String str, String... strArr) {
            str.getClass();
            strArr.getClass();
            ArrayList arrayList = new ArrayList(2);
            arrayList.add(str);
            if (strArr.length > 0) {
                arrayList.ensureCapacity(arrayList.size() + strArr.length);
                Collections.addAll(arrayList, strArr);
            }
            this((String[]) arrayList.toArray(new String[arrayList.size()]));
        }

        public abstract void onInvalidated(Set<String> set);

        public Observer(String[] strArr) {
            strArr.getClass();
            this.a = strArr;
        }
    }

    public final Flow<Set<String>> createFlow(String... strArr) {
        strArr.getClass();
        return createFlow(strArr, true);
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public InvalidationTracker(RoomDatabase roomDatabase, String... strArr) {
        roomDatabase.getClass();
        strArr.getClass();
        z40 z40Var = z40.INSTANCE;
        z40Var.getClass();
        z40Var.getClass();
        this(roomDatabase, z40Var, z40Var, (String[]) Arrays.copyOf(strArr, strArr.length));
    }
}
