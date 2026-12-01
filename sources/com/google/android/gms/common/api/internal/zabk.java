package com.google.android.gms.common.api.internal;

import android.content.Context;
import android.os.Bundle;
import android.os.DeadObjectException;
import android.os.Handler;
import android.os.Looper;
import android.os.Message;
import android.os.RemoteException;
import android.util.Log;
import android.util.SparseIntArray;
import androidx.work.PeriodicWorkRequest;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.Feature;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApi;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.tasks.TaskCompletionSource;
import defpackage.af;
import defpackage.bk2;
import defpackage.d72;
import defpackage.dl2;
import defpackage.e03;
import defpackage.gv0;
import defpackage.h2;
import defpackage.hk2;
import defpackage.ib;
import defpackage.jb;
import defpackage.jj1;
import defpackage.jv1;
import defpackage.k11;
import defpackage.kv1;
import defpackage.ne;
import defpackage.nj2;
import defpackage.pj2;
import defpackage.q92;
import defpackage.tj2;
import defpackage.vn;
import defpackage.xq2;
import defpackage.yj2;
import defpackage.yk2;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.LinkedList;
import java.util.Map;
import java.util.Objects;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zabk implements GoogleApiClient.ConnectionCallbacks, GoogleApiClient.OnConnectionFailedListener {
    public final LinkedList a;
    public final Api.Client b;
    public final ApiKey c;
    public final zaaa d;
    public final HashSet e;
    public final HashMap f;
    public final int g;
    public final bk2 h;
    public boolean i;
    public final ArrayList j;
    public ConnectionResult k;
    public int l;
    public final /* synthetic */ GoogleApiManager m;

    public zabk(GoogleApiManager googleApiManager, GoogleApi googleApi) {
        Objects.requireNonNull(googleApiManager);
        this.m = googleApiManager;
        this.a = new LinkedList();
        this.e = new HashSet();
        this.f = new HashMap();
        this.j = new ArrayList();
        this.k = null;
        this.l = 0;
        yk2 yk2Var = googleApiManager.n;
        Api.Client clientZaf = googleApi.zaf(yk2Var.getLooper(), this);
        this.b = clientZaf;
        this.c = googleApi.getApiKey();
        this.d = new zaaa();
        this.g = googleApi.zab();
        if (!clientZaf.requiresSignIn()) {
            this.h = null;
            return;
        }
        Context context = googleApiManager.e;
        vn vnVarA = googleApi.a();
        this.h = new bk2(context, yk2Var, new xq2((jb) vnVarA.d, (String) vnVarA.b, (String) vnVarA.c, (kv1) vnVarA.e));
    }

    public final void a() {
        Api.Client client = this.b;
        zah();
        j(ConnectionResult.RESULT_SUCCESS);
        if (this.i) {
            GoogleApiManager googleApiManager = this.m;
            yk2 yk2Var = googleApiManager.n;
            ApiKey apiKey = this.c;
            yk2Var.removeMessages(11, apiKey);
            googleApiManager.n.removeMessages(9, apiKey);
            this.i = false;
        }
        Iterator it = this.f.values().iterator();
        while (it.hasNext()) {
            RegisterListenerMethod registerListenerMethod = ((yj2) it.next()).zaa;
            if (k(registerListenerMethod.getRequiredFeatures()) != null) {
                it.remove();
            } else {
                try {
                    registerListenerMethod.registerListener(client, new TaskCompletionSource<>());
                } catch (DeadObjectException unused) {
                    onConnectionSuspended(3);
                    client.disconnect("DeadObjectException thrown while calling register listener method.");
                } catch (RemoteException e) {
                    e = e;
                    Log.e("GoogleApiManager", "Failed to register listener on re-connection.", e);
                    it.remove();
                } catch (RuntimeException e2) {
                    e = e2;
                    Log.e("GoogleApiManager", "Failed to register listener on re-connection.", e);
                    it.remove();
                }
            }
        }
        d();
        h();
    }

    public final void b(int i) {
        zah();
        this.i = true;
        String lastDisconnectMessage = this.b.getLastDisconnectMessage();
        zaaa zaaaVar = this.d;
        zaaaVar.getClass();
        StringBuilder sb = new StringBuilder("The connection to Google Play services was lost");
        if (i == 1) {
            sb.append(" due to service disconnection.");
        } else if (i == 3) {
            sb.append(" due to dead object exception.");
        }
        if (lastDisconnectMessage != null) {
            sb.append(" Last reason for disconnect: ");
            sb.append(lastDisconnectMessage);
        }
        zaaaVar.a(true, new Status(20, sb.toString()));
        ApiKey apiKey = this.c;
        GoogleApiManager googleApiManager = this.m;
        yk2 yk2Var = googleApiManager.n;
        yk2Var.sendMessageDelayed(Message.obtain(yk2Var, 9, apiKey), 5000L);
        yk2 yk2Var2 = googleApiManager.n;
        yk2Var2.sendMessageDelayed(Message.obtain(yk2Var2, 11, apiKey), 120000L);
        SparseIntArray sparseIntArray = googleApiManager.g.a;
        synchronized (sparseIntArray) {
            sparseIntArray.clear();
        }
        Iterator it = this.f.values().iterator();
        while (it.hasNext()) {
            ((yj2) it.next()).zac.run();
        }
    }

    public final boolean c(ConnectionResult connectionResult) {
        synchronized (GoogleApiManager.q) {
            try {
                GoogleApiManager googleApiManager = this.m;
                if (googleApiManager.k == null || !googleApiManager.l.contains(this.c)) {
                    return false;
                }
                googleApiManager.k.zaf(connectionResult, this.g);
                googleApiManager.f.zae(googleApiManager.e, connectionResult, true);
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void d() {
        LinkedList linkedList = this.a;
        ArrayList arrayList = new ArrayList(linkedList);
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            zai zaiVar = (zai) arrayList.get(i);
            if (!this.b.isConnected()) {
                return;
            }
            if (e(zaiVar)) {
                linkedList.remove(zaiVar);
            }
        }
    }

    public final boolean e(zai zaiVar) {
        if (!(zaiVar instanceof tj2)) {
            zaiVar.zaf(this.d, zap());
            try {
                zaiVar.zag(this);
                return true;
            } catch (DeadObjectException unused) {
                onConnectionSuspended(1);
                this.b.disconnect("DeadObjectException thrown while running ApiCallRunner.");
                return true;
            }
        }
        tj2 tj2Var = (tj2) zaiVar;
        Feature featureK = k(tj2Var.b(this));
        if (featureK == null) {
            zaiVar.zaf(this.d, zap());
            try {
                zaiVar.zag(this);
                return true;
            } catch (DeadObjectException unused2) {
                onConnectionSuspended(1);
                this.b.disconnect("DeadObjectException thrown while running ApiCallRunner.");
                return true;
            }
        }
        String name = this.b.getClass().getName();
        String name2 = featureK.getName();
        long version = featureK.getVersion();
        int length = name.length();
        StringBuilder sb = new StringBuilder(length + 53 + String.valueOf(name2).length() + 2 + String.valueOf(version).length() + 2);
        sb.append(name);
        sb.append(" could not execute call because it requires feature (");
        sb.append(name2);
        sb.append(", ");
        sb.append(version);
        sb.append(").");
        Log.w("GoogleApiManager", sb.toString());
        GoogleApiManager googleApiManager = this.m;
        if (!googleApiManager.o || !tj2Var.c(this)) {
            tj2Var.zae(new q92(featureK));
            return true;
        }
        int iD = tj2Var.d(this);
        nj2 nj2Var = new nj2(this.c, featureK);
        ArrayList arrayList = this.j;
        int iIndexOf = arrayList.indexOf(nj2Var);
        if (iIndexOf >= 0) {
            nj2 nj2Var2 = (nj2) arrayList.get(iIndexOf);
            googleApiManager.n.removeMessages(15, nj2Var2);
            googleApiManager.n.sendMessageDelayed(Message.obtain(googleApiManager.n, 15, nj2Var2), 5000L);
            return false;
        }
        arrayList.add(nj2Var);
        googleApiManager.n.sendMessageDelayed(Message.obtain(googleApiManager.n, 15, nj2Var), 5000L);
        googleApiManager.n.sendMessageDelayed(Message.obtain(googleApiManager.n, 16, nj2Var), 120000L);
        ConnectionResult connectionResult = new ConnectionResult(2, null, null, Integer.valueOf(iD));
        if (c(connectionResult)) {
            String name3 = featureK.getName();
            long version2 = featureK.getVersion();
            StringBuilder sb2 = new StringBuilder(String.valueOf(name3).length() + 61 + String.valueOf(version2).length());
            sb2.append("A dialog should be displayed for missing feature: ");
            sb2.append(name3);
            sb2.append(", version: ");
            sb2.append(version2);
            Log.w("GoogleApiManager", sb2.toString());
            return false;
        }
        if (!googleApiManager.f.zad(googleApiManager.e, connectionResult, this.g)) {
            return false;
        }
        String name4 = featureK.getName();
        long version3 = featureK.getVersion();
        StringBuilder sb3 = new StringBuilder(String.valueOf(name4).length() + 55 + String.valueOf(version3).length());
        sb3.append("Notification displayed for missing feature: ");
        sb3.append(name4);
        sb3.append(", version: ");
        sb3.append(version3);
        Log.w("GoogleApiManager", sb3.toString());
        return false;
    }

    public final void f(Status status, Exception exc, boolean z) {
        e03.d(this.m.n);
        if ((status == null) == (exc == null)) {
            jj1.h("Status XOR exception should be null");
            return;
        }
        Iterator it = this.a.iterator();
        while (it.hasNext()) {
            zai zaiVar = (zai) it.next();
            if (!z || zaiVar.zac == 2) {
                if (status != null) {
                    zaiVar.zad(status);
                } else {
                    zaiVar.zae(exc);
                }
                it.remove();
            }
        }
    }

    public final void g(Status status) {
        e03.d(this.m.n);
        f(status, null, false);
    }

    public final void h() {
        GoogleApiManager googleApiManager = this.m;
        yk2 yk2Var = googleApiManager.n;
        ApiKey apiKey = this.c;
        yk2Var.removeMessages(12, apiKey);
        yk2 yk2Var2 = googleApiManager.n;
        yk2Var2.sendMessageDelayed(yk2Var2.obtainMessage(12, apiKey), googleApiManager.a);
    }

    public final boolean i(boolean z) {
        e03.d(this.m.n);
        Api.Client client = this.b;
        if (!client.isConnected() || !this.f.isEmpty()) {
            return false;
        }
        zaaa zaaaVar = this.d;
        if (zaaaVar.a.isEmpty() && zaaaVar.b.isEmpty()) {
            client.disconnect("Timing out service connection.");
            return true;
        }
        if (!z) {
            return false;
        }
        h();
        return false;
    }

    public final void j(ConnectionResult connectionResult) {
        HashSet hashSet = this.e;
        Iterator it = hashSet.iterator();
        while (it.hasNext()) {
            ((zal) it.next()).zac(this.c, connectionResult, d72.i(connectionResult, ConnectionResult.RESULT_SUCCESS) ? this.b.getEndpointPackageName() : null);
        }
        hashSet.clear();
    }

    public final Feature k(Feature[] featureArr) {
        if (featureArr != null && featureArr.length != 0) {
            Feature[] availableFeatures = this.b.getAvailableFeatures();
            if (availableFeatures == null) {
                availableFeatures = new Feature[0];
            }
            ib ibVar = new ib(availableFeatures.length);
            for (Feature feature : availableFeatures) {
                ibVar.put(feature.getName(), Long.valueOf(feature.getVersion()));
            }
            for (Feature feature2 : featureArr) {
                Long l = (Long) ibVar.get(feature2.getName());
                if (l == null || l.longValue() < feature2.getVersion()) {
                    return feature2;
                }
            }
        }
        return null;
    }

    @Override // com.google.android.gms.common.api.internal.ConnectionCallbacks
    public final void onConnected(Bundle bundle) {
        GoogleApiManager googleApiManager = this.m;
        if (Looper.myLooper() == googleApiManager.n.getLooper()) {
            a();
        } else {
            googleApiManager.n.post(new h2(this, (byte) 22));
        }
    }

    @Override // com.google.android.gms.common.api.internal.OnConnectionFailedListener
    public final void onConnectionFailed(ConnectionResult connectionResult) {
        zac(connectionResult, null);
    }

    @Override // com.google.android.gms.common.api.internal.ConnectionCallbacks
    public final void onConnectionSuspended(int i) {
        GoogleApiManager googleApiManager = this.m;
        if (Looper.myLooper() == googleApiManager.n.getLooper()) {
            b(i);
        } else {
            googleApiManager.n.post(new af(this, i, (byte) 5));
        }
    }

    public final void zaa(ConnectionResult connectionResult, Api api, boolean z) {
        throw null;
    }

    public final void zab(ConnectionResult connectionResult) {
        e03.d(this.m.n);
        Api.Client client = this.b;
        String name = client.getClass().getName();
        String strValueOf = String.valueOf(connectionResult);
        StringBuilder sb = new StringBuilder(name.length() + 25 + strValueOf.length());
        sb.append("onSignInFailed for ");
        sb.append(name);
        sb.append(" with ");
        sb.append(strValueOf);
        client.disconnect(sb.toString());
        zac(connectionResult, null);
    }

    public final void zac(ConnectionResult connectionResult, Exception exc) {
        Object obj;
        GoogleApiManager googleApiManager = this.m;
        e03.d(googleApiManager.n);
        bk2 bk2Var = this.h;
        if (bk2Var != null && (obj = bk2Var.g) != null) {
            ((ne) obj).disconnect();
        }
        zah();
        SparseIntArray sparseIntArray = googleApiManager.g.a;
        synchronized (sparseIntArray) {
            sparseIntArray.clear();
        }
        j(connectionResult);
        if ((this.b instanceof dl2) && connectionResult.getErrorCode() != 24) {
            googleApiManager.b = true;
            yk2 yk2Var = googleApiManager.n;
            yk2Var.sendMessageDelayed(yk2Var.obtainMessage(19), PeriodicWorkRequest.MIN_PERIODIC_FLEX_MILLIS);
        }
        if (connectionResult.getErrorCode() == 4) {
            g(GoogleApiManager.p);
            return;
        }
        if (connectionResult.getErrorCode() == 25) {
            g(GoogleApiManager.c(this.c, connectionResult));
            return;
        }
        LinkedList linkedList = this.a;
        if (linkedList.isEmpty()) {
            this.k = connectionResult;
            return;
        }
        if (exc != null) {
            e03.d(googleApiManager.n);
            f(null, exc, false);
            return;
        }
        boolean z = googleApiManager.o;
        ApiKey apiKey = this.c;
        if (!z) {
            g(GoogleApiManager.c(apiKey, connectionResult));
            return;
        }
        f(GoogleApiManager.c(apiKey, connectionResult), null, true);
        if (linkedList.isEmpty() || c(connectionResult)) {
            return;
        }
        if (googleApiManager.f.zad(googleApiManager.e, connectionResult, this.g)) {
            return;
        }
        if (connectionResult.getErrorCode() == 18) {
            this.i = true;
        }
        if (!this.i) {
            g(GoogleApiManager.c(apiKey, connectionResult));
        } else {
            yk2 yk2Var2 = googleApiManager.n;
            yk2Var2.sendMessageDelayed(Message.obtain(yk2Var2, 9, apiKey), 5000L);
        }
    }

    public final void zad(zai zaiVar) {
        e03.d(this.m.n);
        boolean zIsConnected = this.b.isConnected();
        LinkedList linkedList = this.a;
        if (zIsConnected) {
            if (e(zaiVar)) {
                h();
                return;
            } else {
                linkedList.add(zaiVar);
                return;
            }
        }
        linkedList.add(zaiVar);
        ConnectionResult connectionResult = this.k;
        if (connectionResult == null || !connectionResult.hasResolution()) {
            zam();
        } else {
            zac(this.k, null);
        }
    }

    public final void zae() {
        e03.d(this.m.n);
        g(GoogleApiManager.zaa);
        this.d.zad();
        for (ListenerHolder.ListenerKey listenerKey : (ListenerHolder.ListenerKey[]) this.f.keySet().toArray(new ListenerHolder.ListenerKey[0])) {
            zad(new h(listenerKey, new TaskCompletionSource()));
        }
        j(new ConnectionResult(4));
        Api.Client client = this.b;
        if (client.isConnected()) {
            client.onUserSignOut(new k11(this, (byte) 17));
        }
    }

    public final Api.Client zaf() {
        return this.b;
    }

    public final Map zag() {
        return this.f;
    }

    public final void zah() {
        e03.d(this.m.n);
        this.k = null;
    }

    public final ConnectionResult zai() {
        e03.d(this.m.n);
        return this.k;
    }

    public final void zaj() {
        e03.d(this.m.n);
        if (this.i) {
            zam();
        }
    }

    public final void zak() {
        GoogleApiManager googleApiManager = this.m;
        e03.d(googleApiManager.n);
        boolean z = this.i;
        if (z) {
            if (z) {
                yk2 yk2Var = googleApiManager.n;
                ApiKey apiKey = this.c;
                yk2Var.removeMessages(11, apiKey);
                googleApiManager.n.removeMessages(9, apiKey);
                this.i = false;
            }
            g(googleApiManager.f.isGooglePlayServicesAvailable(googleApiManager.e) == 18 ? new Status(21, "Connection timed out waiting for Google Play services update to complete.") : new Status(22, "API failed to connect while resuming due to an unknown error."));
            this.b.disconnect("Timing out connection while resuming.");
        }
    }

    public final boolean zal() {
        return i(true);
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public final void zam() {
        GoogleApiManager googleApiManager = this.m;
        e03.d(googleApiManager.n);
        Api.Client client = this.b;
        if (client.isConnected() || client.isConnecting()) {
            return;
        }
        try {
            int iA = googleApiManager.g.a(googleApiManager.e, client);
            if (iA != 0) {
                ConnectionResult connectionResult = new ConnectionResult(iA, null);
                String name = client.getClass().getName();
                String string = connectionResult.toString();
                StringBuilder sb = new StringBuilder(name.length() + 35 + string.length());
                sb.append("The service for ");
                sb.append(name);
                sb.append(" is not available: ");
                sb.append(string);
                Log.w("GoogleApiManager", sb.toString());
                zac(connectionResult, null);
                return;
            }
            pj2 pj2Var = new pj2(googleApiManager, client, this.c);
            if (client.requiresSignIn()) {
                bk2 bk2Var = this.h;
                e03.g(bk2Var);
                Object obj = bk2Var.g;
                if (obj != null) {
                    ((ne) obj).disconnect();
                }
                xq2 xq2Var = bk2Var.f;
                xq2Var.f = Integer.valueOf(System.identityHashCode(bk2Var));
                Api.AbstractClientBuilder abstractClientBuilder = bk2Var.d;
                Context context = bk2Var.b;
                Handler handler = bk2Var.c;
                bk2Var.g = (hk2) abstractClientBuilder.a(context, handler.getLooper(), xq2Var, (kv1) xq2Var.e, bk2Var, bk2Var);
                bk2Var.h = pj2Var;
                Set set = bk2Var.e;
                if (set == null || set.isEmpty()) {
                    handler.post(new h2(bk2Var));
                } else {
                    jv1 jv1Var = (jv1) bk2Var.g;
                    jv1Var.getClass();
                    jv1Var.connect(new gv0(jv1Var));
                }
            }
            try {
                client.connect(pj2Var);
            } catch (SecurityException e) {
                zac(new ConnectionResult(10), e);
            }
        } catch (IllegalStateException e2) {
            zac(new ConnectionResult(10), e2);
        }
    }

    public final void zan(zal zalVar) {
        e03.d(this.m.n);
        this.e.add(zalVar);
    }

    public final boolean zap() {
        return this.b.requiresSignIn();
    }

    public final int zaq() {
        return this.g;
    }
}
