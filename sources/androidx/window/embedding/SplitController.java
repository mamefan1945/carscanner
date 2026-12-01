package androidx.window.embedding;

import android.app.Activity;
import android.content.Context;
import defpackage.t2;
import defpackage.wm3;
import java.util.List;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SplitController {
    public static final Companion Companion = new Companion(0);
    public static final boolean sDebug = false;
    public final EmbeddingBackend a;

    public SplitController(EmbeddingBackend embeddingBackend) {
        embeddingBackend.getClass();
        this.a = embeddingBackend;
    }

    public static final SplitController getInstance(Context context) {
        return Companion.getInstance(context);
    }

    public final void clearSplitAttributesCalculator() {
        this.a.p();
    }

    public final SplitSupportStatus getSplitSupportStatus() {
        return this.a.v();
    }

    public final boolean pinTopActivityStack(int i, SplitPinRule splitPinRule) {
        splitPinRule.getClass();
        return this.a.t(i, splitPinRule);
    }

    public final void setSplitAttributesCalculator(Function1<? super SplitAttributesCalculatorParams, SplitAttributes> function1) {
        function1.getClass();
        this.a.u(function1);
    }

    public final Flow<List<SplitInfo>> splitInfoList(Activity activity) {
        activity.getClass();
        return wm3.b(new t2((Object) this, (Object) activity, (Continuation) null, (byte) 7));
    }

    public final void unpinTopActivityStack(int i) {
        this.a.k(i);
    }

    public final void updateSplitAttributes(SplitInfo splitInfo, SplitAttributes splitAttributes) {
        splitInfo.getClass();
        splitAttributes.getClass();
        this.a.n(splitInfo, splitAttributes);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class SplitSupportStatus {
        public final byte a;
        public static final Companion Companion = new Companion(0);
        public static final SplitSupportStatus SPLIT_AVAILABLE = new SplitSupportStatus(0);
        public static final SplitSupportStatus SPLIT_UNAVAILABLE = new SplitSupportStatus(1);
        public static final SplitSupportStatus SPLIT_ERROR_PROPERTY_NOT_DECLARED = new SplitSupportStatus(2);

        /* JADX WARN: Multi-variable type inference failed */
        public SplitSupportStatus(int i) {
            this.a = i;
        }

        public final String toString() {
            byte b = this.a;
            if (b == 0) {
                return "SplitSupportStatus: AVAILABLE";
            }
            if (b != 1) {
                return b != 2 ? "UNKNOWN" : "SplitSupportStatus: ERROR_SPLIT_PROPERTY_NOT_DECLARED";
            }
            return "SplitSupportStatus: UNAVAILABLE";
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            private Companion() {
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final SplitController getInstance(Context context) {
            context.getClass();
            return new SplitController(EmbeddingBackend.Companion.getInstance(context));
        }

        private Companion() {
        }
    }
}
