package defpackage;

import android.app.Activity;
import android.content.Context;
import android.content.ContextWrapper;
import android.graphics.Color;
import android.graphics.Point;
import android.graphics.Rect;
import android.os.Build;
import android.view.Display;
import android.view.View;
import android.view.ViewTreeObserver;
import android.view.WindowManager;
import androidx.appcompat.view.menu.b;
import androidx.appcompat.view.menu.f;
import com.google.android.material.internal.NavigationMenuView;
import com.google.android.material.navigation.NavigationView;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m9 implements ViewTreeObserver.OnGlobalLayoutListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ m9(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // android.view.ViewTreeObserver.OnGlobalLayoutListener
    public final void onGlobalLayout() {
        Activity activity;
        Rect rect;
        byte b = this.a;
        int i = 0;
        Object obj = this.b;
        switch (b) {
            case 0:
                v9 v9Var = (v9) obj;
                if (!v9Var.getInternalPopup().a()) {
                    v9Var.f.m(v9Var.getTextDirection(), v9Var.getTextAlignment());
                }
                ViewTreeObserver viewTreeObserver = v9Var.getViewTreeObserver();
                if (viewTreeObserver != null) {
                    viewTreeObserver.removeOnGlobalLayoutListener(this);
                }
                break;
            case 1:
                s9 s9Var = (s9) obj;
                v9 v9Var2 = s9Var.H;
                if (v9Var2.isAttachedToWindow() && v9Var2.getGlobalVisibleRect(s9Var.F)) {
                    s9Var.r();
                    s9Var.b();
                } else {
                    s9Var.dismiss();
                }
                break;
            case 2:
                b bVar = (b) obj;
                ArrayList arrayList = bVar.h;
                if (bVar.a() && arrayList.size() > 0 && !((ok) arrayList.get(0)).window.y) {
                    View view = bVar.o;
                    if (view != null && view.isShown()) {
                        int size = arrayList.size();
                        while (i < size) {
                            Object obj2 = arrayList.get(i);
                            i++;
                            ((ok) obj2).window.b();
                        }
                    } else {
                        bVar.dismiss();
                    }
                    break;
                }
                break;
            case 3:
                NavigationView navigationView = (NavigationView) obj;
                int[] iArr = navigationView.l;
                navigationView.getLocationOnScreen(iArr);
                boolean z = iArr[1] == 0;
                l51 l51Var = navigationView.i;
                if (l51Var.y != z) {
                    l51Var.y = z;
                    int i2 = (l51Var.b.getChildCount() <= 0 && l51Var.y) ? l51Var.A : 0;
                    NavigationMenuView navigationMenuView = l51Var.a;
                    navigationMenuView.setPadding(0, i2, 0, navigationMenuView.getPaddingBottom());
                }
                navigationView.setDrawTopInsetForeground(z && navigationView.isTopInsetScrimEnabled());
                int i3 = iArr[0];
                navigationView.setDrawLeftInsetForeground(i3 == 0 || navigationView.getWidth() + i3 == 0);
                Context context = navigationView.getContext();
                while (true) {
                    if (!(context instanceof ContextWrapper)) {
                        activity = null;
                    } else if (context instanceof Activity) {
                        activity = (Activity) context;
                    } else {
                        context = ((ContextWrapper) context).getBaseContext();
                    }
                }
                if (activity != null) {
                    WindowManager windowManager = (WindowManager) activity.getSystemService("window");
                    if (Build.VERSION.SDK_INT >= 30) {
                        rect = windowManager.getCurrentWindowMetrics().getBounds();
                    } else {
                        Display defaultDisplay = windowManager.getDefaultDisplay();
                        Point point = new Point();
                        defaultDisplay.getRealSize(point);
                        rect = new Rect();
                        rect.right = point.x;
                        rect.bottom = point.y;
                    }
                    navigationView.setDrawBottomInsetForeground((rect.height() - navigationView.getHeight() == iArr[1]) == true && (Color.alpha(activity.getWindow().getNavigationBarColor()) != 0) == true && navigationView.isBottomInsetScrimEnabled());
                    navigationView.setDrawRightInsetForeground(rect.width() == iArr[0] || rect.width() - navigationView.getWidth() == iArr[0]);
                }
                break;
            default:
                f fVar = (f) obj;
                e01 e01Var = fVar.h;
                if (fVar.a() && !e01Var.y) {
                    View view2 = fVar.m;
                    if (view2 != null && view2.isShown()) {
                        e01Var.b();
                    } else {
                        fVar.dismiss();
                    }
                    break;
                }
                break;
        }
    }
}
