package androidx.window.embedding;

import android.app.Activity;
import android.content.Context;
import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ActivityEmbeddingOptions {
    public static final Bundle setLaunchingActivityStack(Bundle bundle, Context context, ActivityStack activityStack) {
        bundle.getClass();
        context.getClass();
        activityStack.getClass();
        ActivityEmbeddingController companion = ActivityEmbeddingController.Companion.getInstance(context);
        companion.getClass();
        return companion.a.r(bundle, activityStack);
    }

    public static final Bundle setOverlayCreateParams(Bundle bundle, Activity activity, OverlayCreateParams overlayCreateParams) {
        bundle.getClass();
        activity.getClass();
        overlayCreateParams.getClass();
        OverlayController companion = OverlayController.Companion.getInstance(activity);
        companion.getClass();
        return companion.a.i(bundle, overlayCreateParams);
    }
}
