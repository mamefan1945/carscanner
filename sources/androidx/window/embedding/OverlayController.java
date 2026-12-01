package androidx.window.embedding;

import android.content.Context;
import defpackage.t2;
import defpackage.wm3;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class OverlayController {
    public static final Companion Companion = new Companion(0);
    public static final int OVERLAY_FEATURE_VERSION = 8;
    public final EmbeddingBackend a;

    public OverlayController(EmbeddingBackend embeddingBackend) {
        embeddingBackend.getClass();
        this.a = embeddingBackend;
    }

    public static final OverlayController getInstance(Context context) {
        return Companion.getInstance(context);
    }

    public final void clearOverlayAttributesCalculator() {
        this.a.o();
    }

    public final Flow<OverlayInfo> overlayInfo(String str) {
        str.getClass();
        return wm3.b(new t2((Object) this, (Object) str, (Continuation) null, (byte) 4));
    }

    public final void setOverlayAttributesCalculator(Function1<? super OverlayAttributesCalculatorParams, OverlayAttributes> function1) {
        function1.getClass();
        this.a.d(function1);
    }

    public final void updateOverlayAttributes(String str, OverlayAttributes overlayAttributes) {
        str.getClass();
        overlayAttributes.getClass();
        this.a.b(str, overlayAttributes);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final OverlayController getInstance(Context context) {
            context.getClass();
            return new OverlayController(EmbeddingBackend.Companion.getInstance(context));
        }

        private Companion() {
        }
    }
}
