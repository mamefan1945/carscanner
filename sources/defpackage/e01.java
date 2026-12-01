package defpackage;

import android.content.Context;
import android.os.Build;
import android.util.Log;
import android.view.MenuItem;
import android.widget.PopupWindow;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.view.menu.MenuItemImpl;
import java.lang.reflect.Method;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e01 extends bt0 implements tz0 {
    public static final Method E;
    public gv0 D;

    static {
        try {
            if (Build.VERSION.SDK_INT <= 28) {
                E = PopupWindow.class.getDeclaredMethod("setTouchModal", Boolean.TYPE);
            }
        } catch (NoSuchMethodException unused) {
            Log.i("MenuPopupWindow", "Could not find method setTouchModal() on PopupWindow. Oh well.");
        }
    }

    @Override // defpackage.tz0
    public final void e(MenuBuilder menuBuilder, MenuItemImpl menuItemImpl) {
        gv0 gv0Var = this.D;
        if (gv0Var != null) {
            gv0Var.e(menuBuilder, menuItemImpl);
        }
    }

    @Override // defpackage.tz0
    public final void i(MenuBuilder menuBuilder, MenuItem menuItem) {
        gv0 gv0Var = this.D;
        if (gv0Var != null) {
            gv0Var.i(menuBuilder, menuItem);
        }
    }

    @Override // defpackage.bt0
    public final l10 p(Context context, boolean z) {
        d01 d01Var = new d01(context, z);
        d01Var.setHoverListener(this);
        return d01Var;
    }
}
