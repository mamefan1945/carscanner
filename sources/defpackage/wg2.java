package defpackage;

import androidx.work.WorkerParameters;
import androidx.work.impl.utils.StopWorkRunnable;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wg2 {
    public final xd1 a;
    public final TaskExecutor b;

    public wg2(xd1 xd1Var, TaskExecutor taskExecutor) {
        xd1Var.getClass();
        taskExecutor.getClass();
        this.a = xd1Var;
        this.b = taskExecutor;
    }

    public final void a(sx1 sx1Var, WorkerParameters.RuntimeExtras runtimeExtras) {
        sx1Var.getClass();
        this.b.a(new lu(this, sx1Var, runtimeExtras, (byte) 7));
    }

    public final void b(sx1 sx1Var, int i) {
        sx1Var.getClass();
        this.b.a(new StopWorkRunnable(this.a, sx1Var, false, i));
    }
}
