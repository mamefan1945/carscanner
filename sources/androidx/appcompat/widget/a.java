package androidx.appcompat.widget;

import android.content.Context;
import android.content.res.Configuration;
import android.content.res.Resources;
import android.graphics.drawable.Drawable;
import android.os.Parcelable;
import android.util.SparseBooleanArray;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import androidx.appcompat.view.menu.ActionMenuItemView;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.view.menu.MenuItemImpl;
import androidx.appcompat.view.menu.MenuView;
import androidx.appcompat.view.menu.SubMenuBuilder;
import androidx.core.view.ActionProvider;
import defpackage.f01;
import defpackage.ih1;
import defpackage.my1;
import defpackage.o1;
import defpackage.s1;
import defpackage.t1;
import defpackage.u1;
import defpackage.v1;
import defpackage.w1;
import defpackage.w23;
import defpackage.x1;
import defpackage.zz0;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends androidx.appcompat.view.menu.a implements ActionProvider.SubUiVisibilityListener {
    public u1 e;
    public Drawable f;
    public boolean g;
    public boolean h;
    public boolean i;
    public int j;
    public int k;
    public int l;
    public boolean m;
    public final SparseBooleanArray n;
    public v1 o;
    public s1 p;
    public w23 q;
    public t1 r;
    public final w1 s;
    public int t;

    public a(Context context) {
        super(context, ih1.abc_action_menu_layout, ih1.abc_action_menu_item_layout);
        this.n = new SparseBooleanArray();
        this.s = new w1(this);
    }

    @Override // androidx.appcompat.view.menu.a
    public final void a(MenuItemImpl menuItemImpl, f01 f01Var) {
        f01Var.initialize(menuItemImpl, 0);
        ActionMenuItemView actionMenuItemView = (ActionMenuItemView) f01Var;
        actionMenuItemView.setItemInvoker((ActionMenuView) this.mMenuView);
        t1 t1Var = this.r;
        if (t1Var == null) {
            t1Var = new t1(this);
            this.r = t1Var;
        }
        actionMenuItemView.setPopupCallback(t1Var);
    }

    @Override // androidx.appcompat.view.menu.a
    public final View b(MenuItemImpl menuItemImpl, View view, ViewGroup viewGroup) {
        View actionView = menuItemImpl.getActionView();
        if (actionView == null || menuItemImpl.hasCollapsibleActionView()) {
            actionView = super.b(menuItemImpl, view, viewGroup);
        }
        actionView.setVisibility(menuItemImpl.isActionViewExpanded() ? 8 : 0);
        ViewGroup.LayoutParams layoutParams = actionView.getLayoutParams();
        ((ActionMenuView) viewGroup).getClass();
        if (!(layoutParams instanceof ActionMenuView.LayoutParams)) {
            actionView.setLayoutParams(ActionMenuView.a(layoutParams));
        }
        return actionView;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final boolean flagActionItems() {
        ArrayList<MenuItemImpl> visibleItems;
        int size;
        boolean z;
        boolean z2;
        boolean z3;
        MenuBuilder menuBuilder = this.mMenu;
        View view = null;
        boolean z4 = false;
        if (menuBuilder != null) {
            visibleItems = menuBuilder.getVisibleItems();
            size = visibleItems.size();
        } else {
            visibleItems = null;
            size = 0;
        }
        int i = this.l;
        int i2 = this.k;
        int iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(0, 0);
        ViewGroup viewGroup = (ViewGroup) this.mMenuView;
        int i3 = 0;
        boolean z5 = false;
        int i4 = 0;
        int i5 = 0;
        while (true) {
            z = true;
            if (i3 >= size) {
                break;
            }
            MenuItemImpl menuItemImpl = visibleItems.get(i3);
            if (menuItemImpl.requiresActionButton()) {
                i4++;
            } else if (menuItemImpl.requestsActionButton()) {
                i5++;
            } else {
                z5 = true;
            }
            if (this.m && menuItemImpl.isActionViewExpanded()) {
                i = 0;
            }
            i3++;
        }
        if (this.h && (z5 || i5 + i4 > i)) {
            i--;
        }
        int i6 = i - i4;
        SparseBooleanArray sparseBooleanArray = this.n;
        sparseBooleanArray.clear();
        int i7 = 0;
        int i8 = 0;
        while (i7 < size) {
            MenuItemImpl menuItemImpl2 = visibleItems.get(i7);
            if (menuItemImpl2.requiresActionButton()) {
                View viewB = b(menuItemImpl2, view, viewGroup);
                viewB.measure(iMakeMeasureSpec, iMakeMeasureSpec);
                int measuredWidth = viewB.getMeasuredWidth();
                i2 -= measuredWidth;
                if (i8 == 0) {
                    i8 = measuredWidth;
                }
                int groupId = menuItemImpl2.getGroupId();
                if (groupId != 0) {
                    sparseBooleanArray.put(groupId, z);
                }
                menuItemImpl2.setIsActionButton(z);
                z2 = z4;
                z3 = z;
            } else if (menuItemImpl2.requestsActionButton()) {
                int groupId2 = menuItemImpl2.getGroupId();
                boolean z6 = sparseBooleanArray.get(groupId2);
                boolean z7 = ((i6 > 0 || z6) && i2 > 0) ? z : z4;
                if (z7) {
                    View viewB2 = b(menuItemImpl2, view, viewGroup);
                    viewB2.measure(iMakeMeasureSpec, iMakeMeasureSpec);
                    int measuredWidth2 = viewB2.getMeasuredWidth();
                    i2 -= measuredWidth2;
                    if (i8 == 0) {
                        i8 = measuredWidth2;
                    }
                    z7 &= i2 + i8 > 0 ? z : false;
                }
                boolean z8 = z7;
                if (z8 && groupId2 != 0) {
                    sparseBooleanArray.put(groupId2, z);
                } else if (z6) {
                    sparseBooleanArray.put(groupId2, false);
                    int i9 = 0;
                    while (i9 < i7) {
                        MenuItemImpl menuItemImpl3 = visibleItems.get(i9);
                        boolean z9 = z;
                        if (menuItemImpl3.getGroupId() == groupId2) {
                            if (menuItemImpl3.isActionButton()) {
                                i6++;
                            }
                            menuItemImpl3.setIsActionButton(false);
                        }
                        i9++;
                        z = z9;
                    }
                }
                z3 = z;
                if (z8) {
                    i6--;
                }
                menuItemImpl2.setIsActionButton(z8);
                z2 = false;
            } else {
                z2 = z4;
                z3 = z;
                menuItemImpl2.setIsActionButton(z2);
            }
            i7++;
            z4 = z2;
            z = z3;
            view = null;
        }
        return z;
    }

    @Override // androidx.appcompat.view.menu.a, androidx.appcompat.view.menu.MenuPresenter
    public final MenuView getMenuView(ViewGroup viewGroup) {
        MenuView menuView = this.mMenuView;
        MenuView menuView2 = super.getMenuView(viewGroup);
        if (menuView != menuView2) {
            ((ActionMenuView) menuView2).setPresenter(this);
        }
        return menuView2;
    }

    @Override // androidx.appcompat.view.menu.a, androidx.appcompat.view.menu.MenuPresenter
    public final void initForMenu(Context context, MenuBuilder menuBuilder) {
        super.initForMenu(context, menuBuilder);
        Resources resources = context.getResources();
        o1 o1VarA = o1.a(context);
        if (!this.i) {
            this.h = true;
        }
        this.j = o1VarA.a.getResources().getDisplayMetrics().widthPixels / 2;
        this.l = o1VarA.b();
        int measuredWidth = this.j;
        if (this.h) {
            if (this.e == null) {
                u1 u1Var = new u1(this, this.mSystemContext);
                this.e = u1Var;
                if (this.g) {
                    u1Var.setImageDrawable(this.f);
                    this.f = null;
                    this.g = false;
                }
                int iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(0, 0);
                this.e.measure(iMakeMeasureSpec, iMakeMeasureSpec);
            }
            measuredWidth -= this.e.getMeasuredWidth();
        } else {
            this.e = null;
        }
        this.k = measuredWidth;
        float f = resources.getDisplayMetrics().density;
    }

    public final boolean j() {
        Object obj;
        w23 w23Var = this.q;
        if (w23Var != null && (obj = this.mMenuView) != null) {
            ((View) obj).removeCallbacks(w23Var);
            this.q = null;
            return true;
        }
        v1 v1Var = this.o;
        if (v1Var == null) {
            return false;
        }
        if (v1Var.b()) {
            v1Var.i.dismiss();
        }
        return true;
    }

    public final boolean k() {
        v1 v1Var = this.o;
        return v1Var != null && v1Var.b();
    }

    public final void l(Configuration configuration) {
        this.l = o1.a(this.mContext).b();
        MenuBuilder menuBuilder = this.mMenu;
        if (menuBuilder != null) {
            menuBuilder.onItemsChanged(true);
        }
    }

    public final void m(ActionMenuView actionMenuView) {
        this.mMenuView = actionMenuView;
        actionMenuView.initialize(this.mMenu);
    }

    public final boolean n() {
        MenuBuilder menuBuilder;
        boolean z = false;
        if (!this.h || k() || (menuBuilder = this.mMenu) == null || this.mMenuView == null || this.q != null || menuBuilder.getNonActionItems().isEmpty()) {
            return false;
        }
        w23 w23Var = new w23(this, new v1(this, this.mContext, this.mMenu, this.e), (byte) 2, z);
        this.q = w23Var;
        ((View) this.mMenuView).post(w23Var);
        return true;
    }

    @Override // androidx.appcompat.view.menu.a, androidx.appcompat.view.menu.MenuPresenter
    public final void onCloseMenu(MenuBuilder menuBuilder, boolean z) {
        j();
        s1 s1Var = this.p;
        if (s1Var != null && s1Var.b()) {
            s1Var.i.dismiss();
        }
        super.onCloseMenu(menuBuilder, z);
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void onRestoreInstanceState(Parcelable parcelable) {
        int i;
        MenuItem menuItemFindItem;
        if ((parcelable instanceof x1) && (i = ((x1) parcelable).openSubMenuId) > 0 && (menuItemFindItem = this.mMenu.findItem(i)) != null) {
            onSubMenuSelected((SubMenuBuilder) menuItemFindItem.getSubMenu());
        }
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final Parcelable onSaveInstanceState() {
        x1 x1Var = new x1();
        x1Var.openSubMenuId = this.t;
        return x1Var;
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // androidx.appcompat.view.menu.a, androidx.appcompat.view.menu.MenuPresenter
    public final boolean onSubMenuSelected(SubMenuBuilder subMenuBuilder) {
        boolean z;
        if (subMenuBuilder.hasVisibleItems()) {
            SubMenuBuilder subMenuBuilder2 = subMenuBuilder;
            while (subMenuBuilder2.getParentMenu() != this.mMenu) {
                subMenuBuilder2 = (SubMenuBuilder) subMenuBuilder2.getParentMenu();
            }
            MenuItem item = subMenuBuilder2.getItem();
            ViewGroup viewGroup = (ViewGroup) this.mMenuView;
            View view = null;
            view = null;
            if (viewGroup != null) {
                int childCount = viewGroup.getChildCount();
                for (int i = 0; i < childCount; i++) {
                    View childAt = viewGroup.getChildAt(i);
                    if ((childAt instanceof f01) && ((f01) childAt).getItemData() == item) {
                        view = childAt;
                        break;
                    }
                }
            }
            if (view != null) {
                this.t = subMenuBuilder.getItem().getItemId();
                int size = subMenuBuilder.size();
                int i2 = 0;
                while (true) {
                    if (i2 >= size) {
                        z = false;
                        break;
                    }
                    MenuItem item2 = subMenuBuilder.getItem(i2);
                    if (item2.isVisible() && item2.getIcon() != null) {
                        z = true;
                        break;
                    }
                    i2++;
                }
                s1 s1Var = new s1(this, this.mContext, subMenuBuilder, view);
                this.p = s1Var;
                s1Var.g = z;
                zz0 zz0Var = s1Var.i;
                if (zz0Var != null) {
                    zz0Var.f(z);
                }
                s1 s1Var2 = this.p;
                if (!s1Var2.b()) {
                    if (s1Var2.e == null) {
                        my1.k("MenuPopupHelper cannot be used without an anchor");
                        return false;
                    }
                    s1Var2.d(0, 0, false, false);
                }
                super.onSubMenuSelected(subMenuBuilder);
                return true;
            }
        }
        return false;
    }

    @Override // androidx.core.view.ActionProvider.SubUiVisibilityListener
    public final void onSubUiVisibilityChanged(boolean z) {
        if (z) {
            super.onSubMenuSelected(null);
            return;
        }
        MenuBuilder menuBuilder = this.mMenu;
        if (menuBuilder != null) {
            menuBuilder.close(false);
        }
    }

    @Override // androidx.appcompat.view.menu.a, androidx.appcompat.view.menu.MenuPresenter
    public final void updateMenuView(boolean z) {
        super.updateMenuView(z);
        ((View) this.mMenuView).requestLayout();
        MenuBuilder menuBuilder = this.mMenu;
        boolean z2 = false;
        if (menuBuilder != null) {
            ArrayList<MenuItemImpl> actionItems = menuBuilder.getActionItems();
            int size = actionItems.size();
            for (int i = 0; i < size; i++) {
                ActionProvider supportActionProvider = actionItems.get(i).getSupportActionProvider();
                if (supportActionProvider != null) {
                    supportActionProvider.setSubUiVisibilityListener(this);
                }
            }
        }
        MenuBuilder menuBuilder2 = this.mMenu;
        ArrayList<MenuItemImpl> nonActionItems = menuBuilder2 != null ? menuBuilder2.getNonActionItems() : null;
        if (this.h && nonActionItems != null) {
            int size2 = nonActionItems.size();
            if (size2 == 1) {
                z2 = !nonActionItems.get(0).isActionViewExpanded();
            } else if (size2 > 0) {
                z2 = true;
            }
        }
        u1 u1Var = this.e;
        if (z2) {
            if (u1Var == null) {
                u1Var = new u1(this, this.mSystemContext);
                this.e = u1Var;
            }
            ViewGroup viewGroup = (ViewGroup) u1Var.getParent();
            if (viewGroup != this.mMenuView) {
                if (viewGroup != null) {
                    viewGroup.removeView(this.e);
                }
                ActionMenuView actionMenuView = (ActionMenuView) this.mMenuView;
                actionMenuView.addView(this.e, actionMenuView.generateOverflowButtonLayoutParams());
            }
        } else if (u1Var != null) {
            Object parent = u1Var.getParent();
            Object obj = this.mMenuView;
            if (parent == obj) {
                ((ViewGroup) obj).removeView(this.e);
            }
        }
        ((ActionMenuView) this.mMenuView).setOverflowReserved(this.h);
    }
}
