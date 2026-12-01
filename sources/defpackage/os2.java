package defpackage;

import android.location.Location;
import com.google.android.gms.location.LocationAvailability;
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.Task;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class os2 implements OnCompleteListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ AtomicReference b;
    public final /* synthetic */ CountDownLatch c;

    public /* synthetic */ os2(AtomicReference atomicReference, CountDownLatch countDownLatch, byte b) {
        this.a = b;
        this.b = atomicReference;
        this.c = countDownLatch;
    }

    @Override // com.google.android.gms.tasks.OnCompleteListener
    public final /* synthetic */ void onComplete(Task task) {
        byte b = this.a;
        CountDownLatch countDownLatch = this.c;
        AtomicReference atomicReference = this.b;
        switch (b) {
            case 0:
                if (task.isSuccessful()) {
                    atomicReference.set((LocationAvailability) task.getResult());
                }
                countDownLatch.countDown();
                break;
            default:
                if (task.isSuccessful()) {
                    atomicReference.set((Location) task.getResult());
                }
                countDownLatch.countDown();
                break;
        }
    }
}
