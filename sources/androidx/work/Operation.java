package androidx.work;

import com.google.common.util.concurrent.ListenableFuture;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface Operation {
    public static final State.IN_PROGRESS IN_PROGRESS;
    public static final State.SUCCESS SUCCESS;

    static {
        int i = 0;
        SUCCESS = new State.SUCCESS(i);
        IN_PROGRESS = new State.IN_PROGRESS(i);
    }

    ListenableFuture a();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class State {

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class FAILURE extends State {
            public final Throwable a;

            public FAILURE(Throwable th) {
                this.a = th;
            }

            public Throwable getThrowable() {
                return this.a;
            }

            public final String toString() {
                return "FAILURE (" + this.a.getMessage() + ")";
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class IN_PROGRESS extends State {
            public /* synthetic */ IN_PROGRESS(int i) {
                this();
            }

            public final String toString() {
                return "IN_PROGRESS";
            }

            private IN_PROGRESS() {
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class SUCCESS extends State {
            public /* synthetic */ SUCCESS(int i) {
                this();
            }

            public final String toString() {
                return "SUCCESS";
            }

            private SUCCESS() {
            }
        }
    }
}
