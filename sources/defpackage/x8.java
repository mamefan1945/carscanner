package defpackage;

import android.view.Window;
import androidx.appcompat.app.e;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.view.menu.MenuPresenter;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x8 implements MenuPresenter.Callback {
    public final /* synthetic */ e a;

    public x8(e eVar) {
        this.a = eVar;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter.Callback
    public final void onCloseMenu(MenuBuilder menuBuilder, boolean z) {
        w8 w8Var;
        MenuBuilder rootMenu = menuBuilder.getRootMenu();
        int i = 0;
        boolean z2 = rootMenu != menuBuilder;
        if (z2) {
            menuBuilder = rootMenu;
        }
        e eVar = this.a;
        w8[] w8VarArr = eVar.M;
        int length = w8VarArr != null ? w8VarArr.length : 0;
        while (true) {
            if (i < length) {
                w8Var = w8VarArr[i];
                if (w8Var != null && w8Var.h == menuBuilder) {
                    break;
                } else {
                    i++;
                }
            } else {
                w8Var = null;
                break;
            }
        }
        if (w8Var != null) {
            if (!z2) {
                eVar.k(w8Var, z);
            } else {
                eVar.i(w8Var.a, w8Var, rootMenu);
                eVar.k(w8Var, true);
            }
        }
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter.Callback
    public final boolean onOpenSubMenu(MenuBuilder menuBuilder) {
        Window.Callback callback;
        if (menuBuilder != menuBuilder.getRootMenu()) {
            return true;
        }
        e eVar = this.a;
        if (!eVar.G || (callback = eVar.l.getCallback()) == null || eVar.R) {
            return true;
        }
        callback.onMenuOpened(108, menuBuilder);
        return true;
    }
}
