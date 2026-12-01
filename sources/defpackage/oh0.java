package defpackage;

import android.os.Looper;
import androidx.work.impl.utils.taskexecutor.WorkManagerTaskExecutor;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class oh0 implements Executor {
    public final /* synthetic */ byte a;
    public final Object b;

    public oh0() {
        this.a = (byte) 3;
        yk2 yk2Var = new yk2(Looper.getMainLooper());
        Looper.getMainLooper();
        this.b = yk2Var;
    }

    @Override // java.util.concurrent.Executor
    public final void execute(Runnable runnable) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                ((yk2) obj).post(runnable);
                break;
            case 1:
                ((Executor) obj).execute(new f2(runnable, (byte) 1));
                break;
            case 2:
                ((WorkManagerTaskExecutor) obj).c.post(runnable);
                break;
            default:
                ((yk2) obj).post(runnable);
                break;
        }
    }

    public /* synthetic */ oh0(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    public oh0(Looper looper) {
        this.a = (byte) 0;
        this.b = new yk2(looper, (byte) 3);
    }
}
