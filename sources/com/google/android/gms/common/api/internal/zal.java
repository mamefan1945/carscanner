package com.google.android.gms.common.api.internal;

import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.HasApiKey;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import defpackage.ib;
import defpackage.ud;
import java.util.Iterator;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zal {
    public int d;
    public final ib b = new ib(0);
    public final TaskCompletionSource c = new TaskCompletionSource();
    public boolean e = false;
    public final ib a = new ib(0);

    public zal(Iterable iterable) {
        Iterator it = iterable.iterator();
        while (it.hasNext()) {
            this.a.put(((HasApiKey) it.next()).getApiKey(), null);
        }
        this.d = this.a.c;
    }

    public final Set zaa() {
        return this.a.keySet();
    }

    public final Task zab() {
        return this.c.getTask();
    }

    public final void zac(ApiKey apiKey, ConnectionResult connectionResult, String str) {
        ib ibVar = this.a;
        ibVar.put(apiKey, connectionResult);
        ib ibVar2 = this.b;
        ibVar2.put(apiKey, str);
        this.d--;
        if (!connectionResult.isSuccess()) {
            this.e = true;
        }
        if (this.d == 0) {
            boolean z = this.e;
            TaskCompletionSource taskCompletionSource = this.c;
            if (z) {
                taskCompletionSource.setException(new ud(ibVar, (byte) 0));
            } else {
                taskCompletionSource.setResult(ibVar2);
            }
        }
    }
}
