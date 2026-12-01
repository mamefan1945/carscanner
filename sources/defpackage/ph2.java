package defpackage;

import androidx.work.Worker;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class ph2 implements Function0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Worker b;

    public /* synthetic */ ph2(Worker worker, byte b) {
        this.a = b;
        this.b = worker;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        byte b = this.a;
        Worker worker = this.b;
        switch (b) {
            case 0:
                return worker.doWork();
            default:
                return worker.getForegroundInfo();
        }
    }
}
