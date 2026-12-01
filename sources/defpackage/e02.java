package defpackage;

import android.view.View;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityViewCommand;
import com.google.android.material.behavior.SwipeDismissBehavior;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e02 implements AccessibilityViewCommand {
    public final /* synthetic */ SwipeDismissBehavior a;

    public e02(SwipeDismissBehavior swipeDismissBehavior) {
        this.a = swipeDismissBehavior;
    }

    @Override // androidx.core.view.accessibility.AccessibilityViewCommand
    public final boolean perform(View view, AccessibilityViewCommand.CommandArguments commandArguments) {
        SwipeDismissBehavior swipeDismissBehavior = this.a;
        if (!swipeDismissBehavior.a(view)) {
            return false;
        }
        boolean z = ViewCompat.getLayoutDirection(view) == 1;
        byte b = swipeDismissBehavior.d;
        ViewCompat.offsetLeftAndRight(view, (!(b == 0 && z) && (b != 1 || z)) ? view.getWidth() : -view.getWidth());
        view.setAlpha(qf.HUE_RED);
        return true;
    }
}
