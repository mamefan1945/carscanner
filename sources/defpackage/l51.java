package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.RippleDrawable;
import android.os.Bundle;
import android.os.Parcelable;
import android.util.SparseArray;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.view.menu.MenuItemImpl;
import androidx.appcompat.view.menu.MenuPresenter;
import androidx.appcompat.view.menu.MenuView;
import androidx.appcompat.view.menu.SubMenuBuilder;
import androidx.appcompat.view.menu.c;
import androidx.core.view.ViewCompat;
import com.google.android.material.internal.NavigationMenuView;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l51 implements MenuPresenter {
    public static final int NO_TEXT_APPEARANCE_SET = 0;
    public int A;
    public int B;
    public NavigationMenuView a;
    public LinearLayout b;
    public MenuPresenter.Callback c;
    public MenuBuilder d;
    public boolean e;
    public d51 f;
    public LayoutInflater g;
    public ColorStateList i;
    public ColorStateList l;
    public ColorStateList m;
    public Drawable n;
    public RippleDrawable o;
    public int p;
    public int q;
    public int r;
    public int s;
    public int t;
    public int u;
    public int v;
    public int w;
    public boolean x;
    public int z;
    public int h = 0;
    public int j = 0;
    public boolean k = true;
    public boolean y = true;
    public int C = -1;
    public final i1 D = new i1(this, 6);

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final boolean collapseItemActionView(MenuBuilder menuBuilder, MenuItemImpl menuItemImpl) {
        return false;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final boolean expandItemActionView(MenuBuilder menuBuilder, MenuItemImpl menuItemImpl) {
        return false;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final boolean flagActionItems() {
        return false;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final int getId() {
        return this.e ? 1 : 0;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final MenuView getMenuView(ViewGroup viewGroup) {
        if (this.a == null) {
            NavigationMenuView navigationMenuView = (NavigationMenuView) this.g.inflate(hh1.design_navigation_menu, viewGroup, false);
            this.a = navigationMenuView;
            navigationMenuView.setAccessibilityDelegateCompat(new i51(this, this.a));
            if (this.f == null) {
                d51 d51Var = new d51(this);
                this.f = d51Var;
                d51Var.setHasStableIds(true);
            }
            int i = this.C;
            if (i != -1) {
                this.a.setOverScrollMode(i);
            }
            LinearLayout linearLayout = (LinearLayout) this.g.inflate(hh1.design_navigation_item_header, (ViewGroup) this.a, false);
            this.b = linearLayout;
            ViewCompat.setImportantForAccessibility(linearLayout, 2);
            this.a.setAdapter(this.f);
        }
        return this.a;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void initForMenu(Context context, MenuBuilder menuBuilder) {
        this.g = LayoutInflater.from(context);
        this.d = menuBuilder;
        this.B = context.getResources().getDimensionPixelOffset(ag1.design_navigation_separator_vertical_padding);
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void onCloseMenu(MenuBuilder menuBuilder, boolean z) {
        MenuPresenter.Callback callback = this.c;
        if (callback != null) {
            callback.onCloseMenu(menuBuilder, z);
        }
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void onRestoreInstanceState(Parcelable parcelable) {
        MenuItemImpl menuItemImpl;
        View actionView;
        da1 da1Var;
        if (parcelable instanceof Bundle) {
            Bundle bundle = (Bundle) parcelable;
            SparseArray<Parcelable> sparseParcelableArray = bundle.getSparseParcelableArray(c.VIEWS_TAG);
            if (sparseParcelableArray != null) {
                this.a.restoreHierarchyState(sparseParcelableArray);
            }
            Bundle bundle2 = bundle.getBundle("android:menu:adapter");
            if (bundle2 != null) {
                d51 d51Var = this.f;
                ArrayList arrayList = d51Var.a;
                int i = bundle2.getInt("android:menu:checked", 0);
                if (i != 0) {
                    d51Var.c = true;
                    int size = arrayList.size();
                    for (int i2 = 0; i2 < size; i2++) {
                        f51 f51Var = (f51) arrayList.get(i2);
                        if (f51Var instanceof h51) {
                            MenuItemImpl menuItemImpl2 = ((h51) f51Var).a;
                            if (menuItemImpl2.getItemId() == i) {
                                d51Var.b(menuItemImpl2);
                                break;
                            }
                        }
                    }
                    d51Var.c = false;
                    d51Var.a();
                }
                SparseArray sparseParcelableArray2 = bundle2.getSparseParcelableArray("android:menu:action_views");
                if (sparseParcelableArray2 != null) {
                    int size2 = arrayList.size();
                    for (int i3 = 0; i3 < size2; i3++) {
                        f51 f51Var2 = (f51) arrayList.get(i3);
                        if ((f51Var2 instanceof h51) && (actionView = (menuItemImpl = ((h51) f51Var2).a).getActionView()) != null && (da1Var = (da1) sparseParcelableArray2.get(menuItemImpl.getItemId())) != null) {
                            actionView.restoreHierarchyState(da1Var);
                        }
                    }
                }
            }
            SparseArray<Parcelable> sparseParcelableArray3 = bundle.getSparseParcelableArray("android:menu:header");
            if (sparseParcelableArray3 != null) {
                this.b.restoreHierarchyState(sparseParcelableArray3);
            }
        }
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final Parcelable onSaveInstanceState() {
        MenuItemImpl menuItemImpl;
        View actionView;
        Bundle bundle = new Bundle();
        if (this.a != null) {
            SparseArray<Parcelable> sparseArray = new SparseArray<>();
            this.a.saveHierarchyState(sparseArray);
            bundle.putSparseParcelableArray(c.VIEWS_TAG, sparseArray);
        }
        d51 d51Var = this.f;
        if (d51Var != null) {
            ArrayList arrayList = d51Var.a;
            Bundle bundle2 = new Bundle();
            MenuItemImpl menuItemImpl2 = d51Var.b;
            if (menuItemImpl2 != null) {
                bundle2.putInt("android:menu:checked", menuItemImpl2.getItemId());
            }
            SparseArray<? extends Parcelable> sparseArray2 = new SparseArray<>();
            int size = arrayList.size();
            for (int i = 0; i < size; i++) {
                f51 f51Var = (f51) arrayList.get(i);
                if ((f51Var instanceof h51) && (actionView = (menuItemImpl = ((h51) f51Var).a).getActionView()) != null) {
                    da1 da1Var = new da1();
                    actionView.saveHierarchyState(da1Var);
                    sparseArray2.put(menuItemImpl.getItemId(), da1Var);
                }
            }
            bundle2.putSparseParcelableArray("android:menu:action_views", sparseArray2);
            bundle.putBundle("android:menu:adapter", bundle2);
        }
        if (this.b != null) {
            SparseArray<Parcelable> sparseArray3 = new SparseArray<>();
            this.b.saveHierarchyState(sparseArray3);
            bundle.putSparseParcelableArray("android:menu:header", sparseArray3);
        }
        return bundle;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final boolean onSubMenuSelected(SubMenuBuilder subMenuBuilder) {
        return false;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void setCallback(MenuPresenter.Callback callback) {
        this.c = callback;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void updateMenuView(boolean z) {
        d51 d51Var = this.f;
        if (d51Var != null) {
            d51Var.a();
            d51Var.notifyDataSetChanged();
        }
    }
}
