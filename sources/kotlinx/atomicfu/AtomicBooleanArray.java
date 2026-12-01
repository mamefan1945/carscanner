package kotlinx.atomicfu;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class AtomicBooleanArray {
    public final AtomicBoolean[] a;

    public AtomicBooleanArray(int i) {
        AtomicBoolean[] atomicBooleanArr = new AtomicBoolean[i];
        for (int i2 = 0; i2 < i; i2++) {
            atomicBooleanArr[i2] = AtomicFU.atomic(false);
        }
        this.a = atomicBooleanArr;
    }

    public final AtomicBoolean get(int i) {
        return this.a[i];
    }

    public final int getSize() {
        return this.a.length;
    }
}
