package defpackage;

import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.util.Log;
import androidx.activity.result.contract.ActivityResultContract;
import androidx.fragment.app.FragmentManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xc0 extends ActivityResultContract {
    @Override // androidx.activity.result.contract.ActivityResultContract
    public final Intent createIntent(Context context, Object obj) {
        Bundle bundleExtra;
        gm0 gm0Var = (gm0) obj;
        Intent intent = new Intent(k3.ACTION_INTENT_SENDER_REQUEST);
        Intent intent2 = gm0Var.b;
        if (intent2 != null && (bundleExtra = intent2.getBundleExtra(i3.EXTRA_ACTIVITY_OPTIONS_BUNDLE)) != null) {
            intent.putExtra(i3.EXTRA_ACTIVITY_OPTIONS_BUNDLE, bundleExtra);
            intent2.removeExtra(i3.EXTRA_ACTIVITY_OPTIONS_BUNDLE);
            if (intent2.getBooleanExtra("androidx.fragment.extra.ACTIVITY_OPTIONS_BUNDLE", false)) {
                gm0Var = new gm0(gm0Var.a, null, gm0Var.c, gm0Var.d);
            }
        }
        intent.putExtra(k3.EXTRA_INTENT_SENDER_REQUEST, gm0Var);
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "CreateIntent created the following intent: " + intent);
        }
        return intent;
    }

    @Override // androidx.activity.result.contract.ActivityResultContract
    public final Object parseResult(int i, Intent intent) {
        return new d3(i, intent);
    }
}
