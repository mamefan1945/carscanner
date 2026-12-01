package defpackage;

import androidx.work.Data;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import androidx.work.WorkInfo;
import androidx.work.impl.model.DependencyDao;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import java.util.concurrent.Callable;
import java.util.concurrent.CancellationException;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bi2 extends b02 implements Function2 {
    public boolean e;
    public final /* synthetic */ ei2 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public bi2(ei2 ei2Var, Continuation continuation) {
        super(2, continuation);
        this.f = ei2Var;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new bi2(this.f, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((bi2) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        final zh2 wh2Var;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        final ei2 ei2Var = this.f;
        Continuation continuation = null;
        try {
            if (!z) {
                d72.y(obj);
                hn0 hn0Var = ei2Var.n;
                dc dcVar = new dc(ei2Var, continuation, (byte) 7);
                this.e = true;
                obj = oh.b(hn0Var, dcVar, this);
                if (obj == qtVar) {
                    return qtVar;
                }
            } else {
                if (!z) {
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
            }
            wh2Var = (zh2) obj;
        } catch (qh2 e) {
            wh2Var = new yh2(e.a);
        } catch (CancellationException unused) {
            wh2Var = new wh2();
        } catch (Throwable th) {
            Logger.get().error(gi2.a, "Unexpected error in WorkerWrapper", th);
            wh2Var = new wh2();
        }
        Object objRunInTransaction = ei2Var.i.runInTransaction((Callable<Object>) new Callable() { // from class: ai2
            /* JADX WARN: Code duplicated, block: B:6:0x0023  */
            @Override // java.util.concurrent.Callable
            public final Object call() {
                ei2 ei2Var2 = ei2Var;
                WorkSpec workSpec = ei2Var2.a;
                String str = ei2Var2.c;
                WorkSpecDao workSpecDao = ei2Var2.j;
                zh2 zh2Var = wh2Var;
                boolean z2 = true;
                boolean z3 = false;
                if (zh2Var instanceof xh2) {
                    ListenableWorker.Result result = ((xh2) zh2Var).a;
                    WorkInfo.State state = workSpecDao.getState(str);
                    ei2Var2.i.g().delete(str);
                    if (state == null) {
                        z2 = false;
                    } else if (state == WorkInfo.State.RUNNING) {
                        String str2 = ei2Var2.m;
                        if (result instanceof ListenableWorker.Result.Success) {
                            Logger.get().info(gi2.a, "Worker result SUCCESS for ".concat(str2));
                            if (workSpec.isPeriodic()) {
                                ei2Var2.b();
                            } else {
                                workSpecDao.setState(WorkInfo.State.SUCCEEDED, str);
                                Data outputData = ((ListenableWorker.Result.Success) result).getOutputData();
                                outputData.getClass();
                                workSpecDao.setOutput(str, outputData);
                                long jCurrentTimeMillis = ei2Var2.g.currentTimeMillis();
                                DependencyDao dependencyDao = ei2Var2.k;
                                for (String str3 : dependencyDao.getDependentWorkIds(str)) {
                                    if (workSpecDao.getState(str3) == WorkInfo.State.BLOCKED && dependencyDao.hasCompletedAllPrerequisites(str3)) {
                                        String str4 = gi2.a;
                                        Logger.get().info(str4, "Setting status to enqueued for " + str3);
                                        workSpecDao.setState(WorkInfo.State.ENQUEUED, str3);
                                        workSpecDao.setLastEnqueueTime(str3, jCurrentTimeMillis);
                                    }
                                }
                            }
                        } else if (result instanceof ListenableWorker.Result.Retry) {
                            Logger.get().info(gi2.a, "Worker result RETRY for ".concat(str2));
                            ei2Var2.a(WorkInfo.STOP_REASON_NOT_STOPPED);
                        } else {
                            Logger.get().info(gi2.a, "Worker result FAILURE for ".concat(str2));
                            if (workSpec.isPeriodic()) {
                                ei2Var2.b();
                            } else {
                                ei2Var2.d(result);
                            }
                        }
                        z2 = false;
                    } else if (state.isFinished()) {
                        z2 = false;
                    } else {
                        ei2Var2.a(WorkInfo.STOP_REASON_UNKNOWN);
                    }
                    z3 = z2;
                } else if (zh2Var instanceof wh2) {
                    ei2Var2.d(((wh2) zh2Var).a);
                } else {
                    if (!(zh2Var instanceof yh2)) {
                        throw new tp();
                    }
                    int i = ((yh2) zh2Var).a;
                    if (im0.c(workSpec.getBackOffOnSystemInterruptions(), Boolean.TRUE)) {
                        String str5 = gi2.a;
                        Logger.get().debug(str5, "Worker " + workSpec.workerClassName + " was interrupted. Backing off.");
                        ei2Var2.a(i);
                    } else {
                        WorkInfo.State state2 = workSpecDao.getState(str);
                        if (state2 == null || state2.isFinished()) {
                            String str6 = gi2.a;
                            Logger.get().debug(str6, "Status for " + str + " is " + state2 + " ; not doing any work");
                            z2 = false;
                        } else {
                            String str7 = gi2.a;
                            Logger.get().debug(str7, "Status for " + str + " is " + state2 + "; not doing any work and rescheduling for later execution");
                            workSpecDao.setState(WorkInfo.State.ENQUEUED, str);
                            workSpecDao.setStopReason(str, i);
                            workSpecDao.markWorkSpecScheduled(str, -1L);
                        }
                    }
                    z3 = z2;
                }
                return Boolean.valueOf(z3);
            }
        });
        objRunInTransaction.getClass();
        return objRunInTransaction;
    }
}
