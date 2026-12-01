package defpackage;

import android.content.Context;
import androidx.work.ForegroundUpdater;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.utils.WorkForegroundKt;
import androidx.work.impl.utils.taskexecutor.WorkManagerTaskExecutor;
import com.google.common.util.concurrent.ListenableFuture;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class di2 extends b02 implements Function2 {
    public byte e;
    public final /* synthetic */ ei2 f;
    public final /* synthetic */ ListenableWorker g;
    public final /* synthetic */ ForegroundUpdater h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public di2(ei2 ei2Var, ListenableWorker listenableWorker, ForegroundUpdater foregroundUpdater, Continuation continuation) {
        super(2, continuation);
        this.f = ei2Var;
        this.g = listenableWorker;
        this.h = foregroundUpdater;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new di2(this.f, this.g, this.h, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((di2) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) throws Throwable {
        di2 di2Var;
        ei2 ei2Var = this.f;
        WorkSpec workSpec = ei2Var.a;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        byte b = this.e;
        ListenableWorker listenableWorker = this.g;
        if (b == 0) {
            d72.y(obj);
            Context context = ei2Var.b;
            WorkManagerTaskExecutor workManagerTaskExecutor = ei2Var.e;
            this.e = (byte) 1;
            di2Var = this;
            if (WorkForegroundKt.workForeground(context, workSpec, listenableWorker, this.h, workManagerTaskExecutor, di2Var) != qtVar) {
            }
        }
        if (b != 1) {
            if (b == 2) {
                d72.y(obj);
                return obj;
            }
            my1.k("call to 'resume' before 'invoke' with coroutine");
            return null;
        }
        d72.y(obj);
        di2Var = this;
        String str = gi2.a;
        Logger.get().debug(str, "Starting work for " + workSpec.workerClassName);
        ListenableFuture<ListenableWorker.Result> listenableFutureStartWork = listenableWorker.startWork();
        listenableFutureStartWork.getClass();
        di2Var.e = (byte) 2;
        Object objA = gi2.a(listenableFutureStartWork, listenableWorker, di2Var);
        return objA == qtVar ? qtVar : objA;
    }
}
