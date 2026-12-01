package androidx.work;

import androidx.concurrent.futures.CallbackToFutureAdapter;
import androidx.lifecycle.MutableLiveData;
import androidx.work.Operation;
import androidx.work.Tracer;
import androidx.work.impl.utils.taskexecutor.SerialExecutor;
import com.google.common.util.concurrent.ListenableFuture;
import defpackage.d72;
import defpackage.my1;
import defpackage.o91;
import defpackage.qt;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class OperationKt {
    public static final b a(final Tracer tracer, final String str, final SerialExecutor serialExecutor, final Function0 function0) {
        tracer.getClass();
        serialExecutor.getClass();
        final MutableLiveData mutableLiveData = new MutableLiveData(Operation.IN_PROGRESS);
        ListenableFuture future = CallbackToFutureAdapter.getFuture(new CallbackToFutureAdapter.Resolver() { // from class: m91
            @Override // androidx.concurrent.futures.CallbackToFutureAdapter.Resolver
            public final Object a(final CallbackToFutureAdapter.Completer completer) {
                final Tracer tracer2 = tracer;
                final String str2 = str;
                final Function0 function1 = function0;
                final MutableLiveData mutableLiveData2 = mutableLiveData;
                serialExecutor.execute(new Runnable() { // from class: n91
                    @Override // java.lang.Runnable
                    public final void run() {
                        String str3 = str2;
                        Function0 function2 = function1;
                        MutableLiveData mutableLiveData3 = mutableLiveData2;
                        CallbackToFutureAdapter.Completer completer2 = completer;
                        Tracer tracer3 = tracer2;
                        boolean zIsEnabled = tracer3.isEnabled();
                        if (zIsEnabled) {
                            try {
                                tracer3.b(str3);
                            } catch (Throwable th) {
                                if (zIsEnabled) {
                                    tracer3.d();
                                }
                                throw th;
                            }
                        }
                        try {
                            function2.invoke();
                            Operation.State.SUCCESS success = Operation.SUCCESS;
                            mutableLiveData3.postValue(success);
                            completer2.set(success);
                        } catch (Throwable th2) {
                            mutableLiveData3.postValue(new Operation.State.FAILURE(th2));
                            completer2.setException(th2);
                        }
                        if (zIsEnabled) {
                            tracer3.d();
                        }
                    }
                });
                return w82.INSTANCE;
            }
        });
        future.getClass();
        return new b(mutableLiveData, future);
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final Object await(Operation operation, Continuation<? super Operation.State.SUCCESS> continuation) throws Throwable {
        o91 o91Var;
        if (continuation instanceof o91) {
            o91Var = (o91) continuation;
            int i = o91Var.e;
            if ((i & Integer.MIN_VALUE) != 0) {
                o91Var.e = i - Integer.MIN_VALUE;
            } else {
                o91Var = new o91(continuation);
            }
        } else {
            o91Var = new o91(continuation);
        }
        Object objAwait = o91Var.d;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = o91Var.e;
        if (i2 == 0) {
            d72.y(objAwait);
            ListenableFuture listenableFutureA = operation.a();
            listenableFutureA.getClass();
            o91Var.e = 1;
            objAwait = androidx.concurrent.futures.ListenableFutureKt.await(listenableFutureA, o91Var);
            if (objAwait == qtVar) {
                return qtVar;
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(objAwait);
        }
        objAwait.getClass();
        return objAwait;
    }
}
