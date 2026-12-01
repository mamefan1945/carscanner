package com.google.android.gms.common.api.internal;

import android.app.ActivityManager;
import android.app.Application;
import android.content.Context;
import android.content.pm.PackageManager;
import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import android.os.Message;
import android.os.Process;
import android.os.SystemClock;
import android.util.Log;
import androidx.work.PeriodicWorkRequest;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.Feature;
import com.google.android.gms.common.GoogleApiAvailability;
import com.google.android.gms.common.api.GoogleApi;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import defpackage.ar;
import defpackage.cl2;
import defpackage.d70;
import defpackage.d72;
import defpackage.e03;
import defpackage.eb;
import defpackage.fj2;
import defpackage.g12;
import defpackage.h12;
import defpackage.ia3;
import defpackage.jb;
import defpackage.lj2;
import defpackage.mj3;
import defpackage.ne;
import defpackage.nj2;
import defpackage.nk2;
import defpackage.pl0;
import defpackage.q01;
import defpackage.q92;
import defpackage.rj2;
import defpackage.rm1;
import defpackage.sj2;
import defpackage.sm1;
import defpackage.tj2;
import defpackage.tp;
import defpackage.uy1;
import defpackage.vg0;
import defpackage.xj2;
import defpackage.yd;
import defpackage.yj2;
import defpackage.yk2;
import defpackage.zk2;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.LinkedList;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GoogleApiManager implements Handler.Callback {
    public static GoogleApiManager r;
    public g12 c;
    public cl2 d;
    public final Context e;
    public final GoogleApiAvailability f;
    public final zk2 g;
    public final yk2 n;
    public volatile boolean o;
    public static final Status zaa = new Status(4, "Sign-out occurred while this API call was in progress.");
    public static final Status p = new Status(4, "The user must be signed in to make this API call.");
    public static final Object q = new Object();
    public static volatile boolean s = false;
    public long a = 10000;
    public boolean b = false;
    public final AtomicInteger h = new AtomicInteger(1);
    public final AtomicInteger i = new AtomicInteger(0);
    public final ConcurrentHashMap j = new ConcurrentHashMap(5, 0.75f, 1);
    public zaab k = null;
    public final jb l = new jb(0);
    public final jb m = new jb(0);

    public GoogleApiManager(Context context, Looper looper, GoogleApiAvailability googleApiAvailability) {
        this.o = true;
        this.e = context;
        yk2 yk2Var = new yk2(looper, this);
        Looper.getMainLooper();
        this.n = yk2Var;
        this.f = googleApiAvailability;
        this.g = new zk2(googleApiAvailability);
        PackageManager packageManager = context.getPackageManager();
        Boolean boolValueOf = d72.g;
        if (boolValueOf == null) {
            boolValueOf = Boolean.valueOf(uy1.e() && packageManager.hasSystemFeature("android.hardware.type.automotive"));
            d72.g = boolValueOf;
        }
        if (boolValueOf.booleanValue()) {
            this.o = false;
        }
        yk2Var.sendMessage(yk2Var.obtainMessage(6));
    }

    public static Status c(ApiKey apiKey, ConnectionResult connectionResult) {
        String strZaa = apiKey.zaa();
        String strValueOf = String.valueOf(connectionResult);
        StringBuilder sb = new StringBuilder(String.valueOf(strZaa).length() + 63 + strValueOf.length());
        sb.append("API: ");
        sb.append(strZaa);
        sb.append(" is not available on this device. Connection failed with: ");
        sb.append(strValueOf);
        return new Status(connectionResult, sb.toString());
    }

    public static void reportSignOut() {
        synchronized (q) {
            try {
                GoogleApiManager googleApiManager = r;
                if (googleApiManager != null) {
                    googleApiManager.i.incrementAndGet();
                    yk2 yk2Var = googleApiManager.n;
                    yk2Var.sendMessageAtFrontOfQueue(yk2Var.obtainMessage(10));
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static GoogleApiManager zaa(Context context) {
        GoogleApiManager googleApiManager;
        synchronized (q) {
            try {
                if (r == null) {
                    r = new GoogleApiManager(context.getApplicationContext(), mj3.a().getLooper(), GoogleApiAvailability.getInstance());
                    if (s) {
                        yk2 yk2Var = r.n;
                        Objects.requireNonNull(yk2Var);
                        vg0.C = new d70(yk2Var, (byte) 2);
                    }
                }
                googleApiManager = r;
            } catch (Throwable th) {
                throw th;
            }
        }
        return googleApiManager;
    }

    public static GoogleApiManager zab() {
        GoogleApiManager googleApiManager;
        synchronized (q) {
            e03.h(r, "Must guarantee manager is non-null before using getInstance");
            googleApiManager = r;
        }
        return googleApiManager;
    }

    public static boolean zas() {
        synchronized (q) {
            try {
                if (r != null) {
                    return false;
                }
                s = true;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static boolean zat() {
        return s;
    }

    public final zabk a(GoogleApi googleApi) {
        ApiKey apiKey = googleApi.getApiKey();
        ConcurrentHashMap concurrentHashMap = this.j;
        zabk zabkVar = (zabk) concurrentHashMap.get(apiKey);
        if (zabkVar == null) {
            zabkVar = new zabk(this, googleApi);
            concurrentHashMap.put(apiKey, zabkVar);
        }
        if (zabkVar.zap()) {
            this.m.add(apiKey);
        }
        zabkVar.zam();
        return zabkVar;
    }

    /* JADX WARN: Code duplicated, block: B:21:0x004c  */
    public final void b(TaskCompletionSource taskCompletionSource, int i, GoogleApi googleApi) {
        rj2 rj2Var;
        GoogleApiManager googleApiManager;
        if (i != 0) {
            ApiKey apiKey = googleApi.getApiKey();
            if (d()) {
                sm1 sm1Var = rm1.a().a;
                boolean z = true;
                if (sm1Var != null) {
                    if (sm1Var.b) {
                        boolean z2 = sm1Var.c;
                        zabk zabkVar = (zabk) this.j.get(apiKey);
                        if (zabkVar == null) {
                            z = z2;
                        } else if (zabkVar.zaf() instanceof ne) {
                            ne neVar = (ne) zabkVar.zaf();
                            if (neVar.z == null || neVar.isConnecting()) {
                                z = z2;
                            } else {
                                ar arVarA = rj2.a(zabkVar, neVar, i);
                                if (arVarA != null) {
                                    zabkVar.l++;
                                    z = arVarA.c;
                                }
                            }
                        }
                    }
                    rj2Var = null;
                    googleApiManager = this;
                }
                googleApiManager = this;
                rj2Var = new rj2(googleApiManager, i, apiKey, z ? System.currentTimeMillis() : 0L, z ? SystemClock.elapsedRealtime() : 0L);
            } else {
                rj2Var = null;
                googleApiManager = this;
            }
            if (rj2Var != null) {
                Task task = taskCompletionSource.getTask();
                yk2 yk2Var = googleApiManager.n;
                Objects.requireNonNull(yk2Var);
                task.addOnCompleteListener(new d70(yk2Var, (byte) 3), rj2Var);
            }
        }
    }

    public final boolean d() {
        if (this.b) {
            return false;
        }
        sm1 sm1Var = rm1.a().a;
        if (sm1Var != null && !sm1Var.b) {
            return false;
        }
        int iB = this.g.b(203400000);
        return iB == -1 || iB == 0;
    }

    /* JADX WARN: Code duplicated, block: B:160:0x031b  */
    /* JADX WARN: Code duplicated, block: B:162:0x0321  */
    /* JADX WARN: Code duplicated, block: B:164:0x0364  */
    /* JADX WARN: Code duplicated, block: B:166:0x036e  */
    @Override // android.os.Handler.Callback
    public final boolean handleMessage(Message message) {
        boolean z;
        Feature[] featureArrB;
        int i = message.what;
        long j = PeriodicWorkRequest.MIN_PERIODIC_FLEX_MILLIS;
        zabk zabkVar = null;
        switch (i) {
            case 1:
                if (true == ((Boolean) message.obj).booleanValue()) {
                    j = 10000;
                }
                this.a = j;
                yk2 yk2Var = this.n;
                yk2Var.removeMessages(12);
                Iterator it = this.j.keySet().iterator();
                while (it.hasNext()) {
                    yk2Var.sendMessageDelayed(yk2Var.obtainMessage(12, (ApiKey) it.next()), this.a);
                }
                return true;
            case 2:
                zal zalVar = (zal) message.obj;
                for (ApiKey apiKey : zalVar.zaa()) {
                    zabk zabkVar2 = (zabk) this.j.get(apiKey);
                    if (zabkVar2 == null) {
                        zalVar.zac(apiKey, new ConnectionResult(13), null);
                        return true;
                    }
                    if (zabkVar2.b.isConnected()) {
                        zalVar.zac(apiKey, ConnectionResult.RESULT_SUCCESS, zabkVar2.zaf().getEndpointPackageName());
                    } else {
                        ConnectionResult connectionResultZai = zabkVar2.zai();
                        if (connectionResultZai != null) {
                            zalVar.zac(apiKey, connectionResultZai, null);
                        } else {
                            zabkVar2.zan(zalVar);
                            zabkVar2.zam();
                        }
                    }
                }
                return true;
            case 3:
                for (zabk zabkVar3 : this.j.values()) {
                    zabkVar3.zah();
                    zabkVar3.zam();
                }
                return true;
            case 4:
            case 8:
            case 13:
                xj2 xj2Var = (xj2) message.obj;
                ConcurrentHashMap concurrentHashMap = this.j;
                GoogleApi googleApi = xj2Var.zac;
                zabk zabkVarA = (zabk) concurrentHashMap.get(googleApi.getApiKey());
                if (zabkVarA == null) {
                    zabkVarA = a(googleApi);
                }
                if (!zabkVarA.zap() || this.i.get() == xj2Var.zab) {
                    zabkVarA.zad(xj2Var.zaa);
                    return true;
                }
                xj2Var.zaa.zad(zaa);
                zabkVarA.zae();
                return true;
            case 5:
                int i2 = message.arg1;
                ConnectionResult connectionResult = (ConnectionResult) message.obj;
                for (zabk zabkVar4 : this.j.values()) {
                    if (zabkVar4.zaq() == i2) {
                        zabkVar = zabkVar4;
                        if (zabkVar != null) {
                            StringBuilder sb = new StringBuilder(String.valueOf(i2).length() + 65);
                            sb.append("Could not find API instance ");
                            sb.append(i2);
                            sb.append(" while trying to fail enqueued calls.");
                            Log.wtf("GoogleApiManager", sb.toString(), new Exception());
                            return true;
                        }
                        if (connectionResult.getErrorCode() == 13) {
                            zabkVar.g(c(zabkVar.c, connectionResult));
                            return true;
                        }
                        String errorString = this.f.getErrorString(connectionResult.getErrorCode());
                        String errorMessage = connectionResult.getErrorMessage();
                        StringBuilder sb2 = new StringBuilder(String.valueOf(errorString).length() + 69 + String.valueOf(errorMessage).length());
                        sb2.append("Error resolution was canceled by the user, original error message: ");
                        sb2.append(errorString);
                        sb2.append(": ");
                        sb2.append(errorMessage);
                        zabkVar.g(new Status(17, sb2.toString()));
                        return true;
                    }
                }
                if (zabkVar != null) {
                    StringBuilder sb3 = new StringBuilder(String.valueOf(i2).length() + 65);
                    sb3.append("Could not find API instance ");
                    sb3.append(i2);
                    sb3.append(" while trying to fail enqueued calls.");
                    Log.wtf("GoogleApiManager", sb3.toString(), new Exception());
                    return true;
                }
                if (connectionResult.getErrorCode() == 13) {
                    zabkVar.g(c(zabkVar.c, connectionResult));
                    return true;
                }
                String errorString2 = this.f.getErrorString(connectionResult.getErrorCode());
                String errorMessage2 = connectionResult.getErrorMessage();
                StringBuilder sb4 = new StringBuilder(String.valueOf(errorString2).length() + 69 + String.valueOf(errorMessage2).length());
                sb4.append("Error resolution was canceled by the user, original error message: ");
                sb4.append(errorString2);
                sb4.append(": ");
                sb4.append(errorMessage2);
                zabkVar.g(new Status(17, sb4.toString()));
                return true;
            case 6:
                Context context = this.e;
                if (context.getApplicationContext() instanceof Application) {
                    Application application = (Application) context.getApplicationContext();
                    yd ydVar = yd.e;
                    synchronized (ydVar) {
                        try {
                            if (!ydVar.d) {
                                application.registerActivityLifecycleCallbacks(ydVar);
                                application.registerComponentCallbacks(ydVar);
                                ydVar.d = true;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    ydVar.a(new lj2(this));
                    AtomicBoolean atomicBoolean = ydVar.a;
                    AtomicBoolean atomicBoolean2 = ydVar.b;
                    if (atomicBoolean2.get()) {
                        z = atomicBoolean.get();
                    } else {
                        Boolean boolValueOf = ia3.d;
                        if (boolValueOf == null) {
                            if (Build.VERSION.SDK_INT >= 28) {
                                boolValueOf = Boolean.valueOf(Process.isIsolated());
                            } else {
                                try {
                                    Object objInvoke = Process.class.getDeclaredMethod("isIsolated", null).invoke(null, null);
                                    Object[] objArr = new Object[0];
                                    if (objInvoke == null) {
                                        throw new tp(pl0.M("expected a non-null reference", objArr));
                                    }
                                    boolValueOf = (Boolean) objInvoke;
                                } catch (ReflectiveOperationException unused) {
                                    boolValueOf = Boolean.FALSE;
                                }
                            }
                            ia3.d = boolValueOf;
                        }
                        if (boolValueOf.booleanValue()) {
                            z = true;
                        } else {
                            ActivityManager.RunningAppProcessInfo runningAppProcessInfo = new ActivityManager.RunningAppProcessInfo();
                            ActivityManager.getMyMemoryState(runningAppProcessInfo);
                            if (!atomicBoolean2.getAndSet(true) && runningAppProcessInfo.importance > 100) {
                                atomicBoolean.set(true);
                            }
                            z = atomicBoolean.get();
                        }
                    }
                    if (!z) {
                        this.a = PeriodicWorkRequest.MIN_PERIODIC_FLEX_MILLIS;
                    }
                }
                return true;
            case 7:
                a((GoogleApi) message.obj);
                return true;
            case 9:
                ConcurrentHashMap concurrentHashMap2 = this.j;
                if (concurrentHashMap2.containsKey(message.obj)) {
                    ((zabk) concurrentHashMap2.get(message.obj)).zaj();
                    return true;
                }
                return true;
            case 10:
                jb jbVar = this.m;
                jbVar.getClass();
                eb ebVar = new eb(jbVar);
                while (ebVar.hasNext()) {
                    zabk zabkVar5 = (zabk) this.j.remove((ApiKey) ebVar.next());
                    if (zabkVar5 != null) {
                        zabkVar5.zae();
                    }
                }
                jbVar.clear();
                return true;
            case 11:
                ConcurrentHashMap concurrentHashMap3 = this.j;
                if (concurrentHashMap3.containsKey(message.obj)) {
                    ((zabk) concurrentHashMap3.get(message.obj)).zak();
                    return true;
                }
                return true;
            case 12:
                ConcurrentHashMap concurrentHashMap4 = this.j;
                if (concurrentHashMap4.containsKey(message.obj)) {
                    ((zabk) concurrentHashMap4.get(message.obj)).zal();
                    return true;
                }
                return true;
            case 14:
                fj2 fj2Var = (fj2) message.obj;
                ApiKey apiKey2 = fj2Var.a;
                ConcurrentHashMap concurrentHashMap5 = this.j;
                if (concurrentHashMap5.containsKey(apiKey2)) {
                    fj2Var.b.setResult(Boolean.valueOf(((zabk) concurrentHashMap5.get(apiKey2)).i(false)));
                    return true;
                }
                fj2Var.b.setResult(Boolean.FALSE);
                return true;
            case 15:
                nj2 nj2Var = (nj2) message.obj;
                ConcurrentHashMap concurrentHashMap6 = this.j;
                if (concurrentHashMap6.containsKey(nj2Var.a)) {
                    zabk zabkVar6 = (zabk) concurrentHashMap6.get(nj2Var.a);
                    if (zabkVar6.j.contains(nj2Var) && !zabkVar6.i) {
                        if (zabkVar6.b.isConnected()) {
                            zabkVar6.d();
                            return true;
                        }
                        zabkVar6.zam();
                        return true;
                    }
                }
                return true;
            case 16:
                nj2 nj2Var2 = (nj2) message.obj;
                ConcurrentHashMap concurrentHashMap7 = this.j;
                if (concurrentHashMap7.containsKey(nj2Var2.a)) {
                    zabk zabkVar7 = (zabk) concurrentHashMap7.get(nj2Var2.a);
                    if (zabkVar7.j.remove(nj2Var2)) {
                        GoogleApiManager googleApiManager = zabkVar7.m;
                        googleApiManager.n.removeMessages(15, nj2Var2);
                        googleApiManager.n.removeMessages(16, nj2Var2);
                        Feature feature = nj2Var2.b;
                        LinkedList<zai> linkedList = zabkVar7.a;
                        ArrayList arrayList = new ArrayList(linkedList.size());
                        for (zai zaiVar : linkedList) {
                            if ((zaiVar instanceof tj2) && (featureArrB = ((tj2) zaiVar).b(zabkVar7)) != null) {
                                int length = featureArrB.length;
                                for (int i3 = 0; i3 < length; i3++) {
                                    if (d72.i(featureArrB[i3], feature)) {
                                        if (i3 < 0) {
                                        }
                                        arrayList.add(zaiVar);
                                    }
                                    break;
                                }
                            }
                        }
                        int size = arrayList.size();
                        for (int i4 = 0; i4 < size; i4++) {
                            zai zaiVar2 = (zai) arrayList.get(i4);
                            linkedList.remove(zaiVar2);
                            zaiVar2.zae(new q92(feature));
                        }
                    }
                }
                return true;
            case 17:
                g12 g12Var = this.c;
                if (g12Var != null) {
                    if (g12Var.a > 0 || d()) {
                        cl2 cl2Var = this.d;
                        if (cl2Var == null) {
                            cl2 cl2Var2 = new cl2(this.e, cl2.k, h12.zaa, GoogleApi.Settings.DEFAULT_SETTINGS);
                            this.d = cl2Var2;
                            cl2Var = cl2Var2;
                        }
                        cl2Var.b(g12Var);
                    }
                    this.c = null;
                    return true;
                }
                return true;
            case 18:
                sj2 sj2Var = (sj2) message.obj;
                long j2 = sj2Var.c;
                if (j2 == 0) {
                    g12 g12Var2 = new g12(sj2Var.b, Arrays.asList(sj2Var.a));
                    cl2 cl2Var3 = this.d;
                    if (cl2Var3 == null) {
                        cl2 cl2Var4 = new cl2(this.e, cl2.k, h12.zaa, GoogleApi.Settings.DEFAULT_SETTINGS);
                        this.d = cl2Var4;
                        cl2Var3 = cl2Var4;
                    }
                    cl2Var3.b(g12Var2);
                    return true;
                }
                g12 g12Var3 = this.c;
                if (g12Var3 != null) {
                    List list = g12Var3.b;
                    if (g12Var3.a != sj2Var.b || (list != null && list.size() >= sj2Var.d)) {
                        this.n.removeMessages(17);
                        g12 g12Var4 = this.c;
                        if (g12Var4 != null) {
                            if (g12Var4.a > 0 || d()) {
                                cl2 cl2Var5 = this.d;
                                if (cl2Var5 == null) {
                                    cl2 cl2Var6 = new cl2(this.e, cl2.k, h12.zaa, GoogleApi.Settings.DEFAULT_SETTINGS);
                                    this.d = cl2Var6;
                                    cl2Var5 = cl2Var6;
                                }
                                cl2Var5.b(g12Var4);
                            }
                            this.c = null;
                        }
                    } else {
                        g12 g12Var5 = this.c;
                        q01 q01Var = sj2Var.a;
                        List arrayList2 = g12Var5.b;
                        if (arrayList2 == null) {
                            arrayList2 = new ArrayList();
                            g12Var5.b = arrayList2;
                        }
                        arrayList2.add(q01Var);
                    }
                }
                if (this.c == null) {
                    ArrayList arrayList3 = new ArrayList();
                    arrayList3.add(sj2Var.a);
                    this.c = new g12(sj2Var.b, arrayList3);
                    yk2 yk2Var2 = this.n;
                    yk2Var2.sendMessageDelayed(yk2Var2.obtainMessage(17), j2);
                    return true;
                }
                return true;
            case 19:
                this.b = false;
                return true;
            default:
                StringBuilder sb5 = new StringBuilder(String.valueOf(i).length() + 20);
                sb5.append("Unknown message id: ");
                sb5.append(i);
                Log.w("GoogleApiManager", sb5.toString());
                return false;
        }
    }

    public final int zac() {
        return this.h.getAndIncrement();
    }

    public final void zad(GoogleApi googleApi) {
        yk2 yk2Var = this.n;
        yk2Var.sendMessage(yk2Var.obtainMessage(7, googleApi));
    }

    public final void zae(zaab zaabVar) {
        synchronized (q) {
            try {
                if (this.k != zaabVar) {
                    this.k = zaabVar;
                    this.l.clear();
                }
                this.l.addAll(zaabVar.b);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final Task zah(Iterable iterable) {
        zal zalVar = new zal(iterable);
        yk2 yk2Var = this.n;
        yk2Var.sendMessage(yk2Var.obtainMessage(2, zalVar));
        return zalVar.zab();
    }

    public final void zai() {
        yk2 yk2Var = this.n;
        yk2Var.sendMessage(yk2Var.obtainMessage(3));
    }

    public final Task zaj(GoogleApi googleApi) {
        fj2 fj2Var = new fj2(googleApi.getApiKey());
        yk2 yk2Var = this.n;
        yk2Var.sendMessage(yk2Var.obtainMessage(14, fj2Var));
        return fj2Var.b.getTask();
    }

    public final void zak(GoogleApi googleApi, int i, BaseImplementation.ApiMethodImpl apiMethodImpl) {
        xj2 xj2Var = new xj2(new f(i, apiMethodImpl), this.i.get(), googleApi);
        yk2 yk2Var = this.n;
        yk2Var.sendMessage(yk2Var.obtainMessage(4, xj2Var));
    }

    public final void zal(GoogleApi googleApi, int i, TaskApiCall taskApiCall, TaskCompletionSource taskCompletionSource, StatusExceptionMapper statusExceptionMapper) {
        b(taskCompletionSource, taskApiCall.zab(), googleApi);
        xj2 xj2Var = new xj2(new nk2(i, taskApiCall, taskCompletionSource, statusExceptionMapper), this.i.get(), googleApi);
        yk2 yk2Var = this.n;
        yk2Var.sendMessage(yk2Var.obtainMessage(4, xj2Var));
    }

    public final Task zan(GoogleApi googleApi, RegisterListenerMethod registerListenerMethod, UnregisterListenerMethod unregisterListenerMethod, Runnable runnable) {
        TaskCompletionSource taskCompletionSource = new TaskCompletionSource();
        b(taskCompletionSource, registerListenerMethod.zab(), googleApi);
        xj2 xj2Var = new xj2(new g(new yj2(registerListenerMethod, unregisterListenerMethod, runnable), taskCompletionSource), this.i.get(), googleApi);
        yk2 yk2Var = this.n;
        yk2Var.sendMessage(yk2Var.obtainMessage(8, xj2Var));
        return taskCompletionSource.getTask();
    }

    public final Task zao(GoogleApi googleApi, ListenerHolder.ListenerKey listenerKey, int i) {
        TaskCompletionSource taskCompletionSource = new TaskCompletionSource();
        b(taskCompletionSource, i, googleApi);
        xj2 xj2Var = new xj2(new h(listenerKey, taskCompletionSource), this.i.get(), googleApi);
        yk2 yk2Var = this.n;
        yk2Var.sendMessage(yk2Var.obtainMessage(13, xj2Var));
        return taskCompletionSource.getTask();
    }

    public final void zaq(ConnectionResult connectionResult, int i) {
        if (this.f.zad(this.e, connectionResult, i)) {
            return;
        }
        yk2 yk2Var = this.n;
        yk2Var.sendMessage(yk2Var.obtainMessage(5, i, 0, connectionResult));
    }
}
