package androidx.work.impl.utils;

import androidx.work.Logger;
import defpackage.ei2;
import defpackage.sx1;
import defpackage.xd1;
import java.lang.reflect.InvocationTargetException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class StopWorkRunnable implements Runnable {
    public final xd1 a;
    public final sx1 b;
    public final boolean c;
    public final int d;

    public StopWorkRunnable(xd1 xd1Var, sx1 sx1Var, boolean z, int i) {
        xd1Var.getClass();
        sx1Var.getClass();
        this.a = xd1Var;
        this.b = sx1Var;
        this.c = z;
        this.d = i;
    }

    @Override // java.lang.Runnable
    public void run() throws IllegalAccessException, InvocationTargetException {
        boolean zI;
        ei2 ei2VarC;
        boolean z = this.c;
        xd1 xd1Var = this.a;
        sx1 sx1Var = this.b;
        if (z) {
            int i = this.d;
            xd1Var.getClass();
            String workSpecId = sx1Var.a.getWorkSpecId();
            synchronized (xd1Var.k) {
                ei2VarC = xd1Var.c(workSpecId);
            }
            zI = xd1.f(workSpecId, ei2VarC, i);
        } else {
            zI = xd1Var.i(sx1Var, this.d);
        }
        Logger.get().debug(Logger.tagWithPrefix("StopWorkRunnable"), "StopWorkRunnable for " + this.b.a.getWorkSpecId() + "; Processor.stopWork = " + zI);
    }
}
