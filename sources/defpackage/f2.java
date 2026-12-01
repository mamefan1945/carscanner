package defpackage;

import android.os.Process;
import com.google.android.datatransport.runtime.logging.Logging;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f2 implements Runnable {
    public final /* synthetic */ byte a;
    public final Runnable b;

    public /* synthetic */ f2(Runnable runnable, byte b) {
        this.a = b;
        this.b = runnable;
    }

    @Override // java.lang.Runnable
    public final void run() {
        switch (this.a) {
            case 0:
                Process.setThreadPriority(10);
                this.b.run();
                break;
            case 1:
                try {
                    this.b.run();
                } catch (Exception e) {
                    Logging.e("Executor", "Background execution failure.", e);
                    return;
                }
                break;
            default:
                Process.setThreadPriority(0);
                this.b.run();
                break;
        }
    }
}
