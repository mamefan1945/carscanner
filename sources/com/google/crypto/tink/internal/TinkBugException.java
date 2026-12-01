package com.google.crypto.tink.internal;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TinkBugException extends RuntimeException {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ThrowingRunnable {
        void run();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ThrowingSupplier<T> {
        Object get();
    }

    public TinkBugException(String str) {
        super(str);
    }

    public static <T> T exceptionIsBug(ThrowingSupplier<T> throwingSupplier) {
        try {
            return (T) throwingSupplier.get();
        } catch (Exception e) {
            throw new TinkBugException(e);
        }
    }

    public TinkBugException(String str, Throwable th) {
        super(str, th);
    }

    public TinkBugException(Throwable th) {
        super(th);
    }

    public static void exceptionIsBug(ThrowingRunnable throwingRunnable) {
        try {
            throwingRunnable.run();
        } catch (Exception e) {
            throw new TinkBugException(e);
        }
    }
}
