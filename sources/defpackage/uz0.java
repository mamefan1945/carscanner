package defpackage;

import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.view.menu.MenuItemImpl;
import androidx.core.view.ActionProvider;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uz0 implements ActionProvider.VisibilityListener {
    public final /* synthetic */ MenuItemImpl a;

    public uz0(MenuItemImpl menuItemImpl) {
        this.a = menuItemImpl;
    }

    @Override // androidx.core.view.ActionProvider.VisibilityListener
    public final void onActionProviderVisibilityChanged(boolean z) {
        MenuBuilder menuBuilder = this.a.n;
        menuBuilder.h = true;
        menuBuilder.onItemsChanged(true);
    }
}
