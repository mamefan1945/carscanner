package androidx.window.embedding;

import android.app.Activity;
import android.content.Context;
import defpackage.t2;
import defpackage.wm3;
import java.util.Set;
import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ActivityEmbeddingController {
    public static final Companion Companion = new Companion(0);
    public final EmbeddingBackend a;

    public ActivityEmbeddingController(EmbeddingBackend embeddingBackend) {
        embeddingBackend.getClass();
        this.a = embeddingBackend;
    }

    public static final ActivityEmbeddingController getInstance(Context context) {
        return Companion.getInstance(context);
    }

    public final Flow<EmbeddedActivityWindowInfo> embeddedActivityWindowInfo(Activity activity) {
        activity.getClass();
        return wm3.b(new t2((Object) this, (Object) activity, (Continuation) null, (byte) 0));
    }

    public final void finishActivityStacks(Set<ActivityStack> set) {
        set.getClass();
        this.a.m(set);
    }

    public final ActivityStack getActivityStack(Activity activity) {
        activity.getClass();
        return this.a.x(activity);
    }

    public final void invalidateVisibleActivityStacks() {
        this.a.z();
    }

    public final boolean isActivityEmbedded(Activity activity) {
        activity.getClass();
        return this.a.h(activity);
    }

    public final void setEmbeddingConfiguration(EmbeddingConfiguration embeddingConfiguration) {
        embeddingConfiguration.getClass();
        this.a.w(embeddingConfiguration);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final ActivityEmbeddingController getInstance(Context context) {
            context.getClass();
            return new ActivityEmbeddingController(EmbeddingBackend.Companion.getInstance(context));
        }

        private Companion() {
        }
    }
}
