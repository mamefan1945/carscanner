package com.google.android.gms.ads.internal.offline.buffering;

import android.content.Context;
import android.os.RemoteException;
import androidx.work.ListenableWorker;
import androidx.work.Worker;
import androidx.work.WorkerParameters;
import defpackage.bx2;
import defpackage.dx2;
import defpackage.is2;
import defpackage.nn2;
import defpackage.nv2;
import defpackage.xq2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class OfflinePingSender extends Worker {
    public final dx2 e;

    public OfflinePingSender(Context context, WorkerParameters workerParameters) {
        super(context, workerParameters);
        xq2 xq2Var = is2.e.b;
        nv2 nv2Var = new nv2();
        xq2Var.getClass();
        this.e = (dx2) new nn2(context, nv2Var).d(context, false);
    }

    @Override // androidx.work.Worker
    public final ListenableWorker.Result doWork() {
        try {
            bx2 bx2Var = (bx2) this.e;
            bx2Var.n1(bx2Var.i1(), 3);
            return ListenableWorker.Result.success();
        } catch (RemoteException unused) {
            return ListenableWorker.Result.failure();
        }
    }
}
