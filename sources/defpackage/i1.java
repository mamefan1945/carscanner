package defpackage;

import android.R;
import android.content.res.TypedArray;
import android.os.Message;
import android.view.View;
import androidx.appcompat.app.ActionBarDrawerToggle;
import androidx.appcompat.view.ActionMode;
import androidx.appcompat.view.menu.MenuItemImpl;
import androidx.appcompat.widget.Toolbar;
import androidx.drawerlayout.widget.DrawerLayout;
import com.google.android.material.bottomsheet.BottomSheetDialog;
import com.google.android.material.internal.NavigationMenuItemView;
import com.google.android.material.navigation.NavigationBarItemView;
import com.google.android.material.navigation.NavigationBarMenuView;
import com.google.android.material.timepicker.g;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i1 implements View.OnClickListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ i1(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        Message messageObtain;
        Message message;
        Message message2;
        Message message3;
        byte b = this.a;
        boolean z = true;
        Object obj = this.b;
        switch (b) {
            case 0:
                ((ActionMode) obj).finish();
                break;
            case 1:
                ActionBarDrawerToggle actionBarDrawerToggle = (ActionBarDrawerToggle) obj;
                if (!actionBarDrawerToggle.f) {
                    View.OnClickListener onClickListener = actionBarDrawerToggle.j;
                    if (onClickListener != null) {
                        onClickListener.onClick(view);
                    }
                } else {
                    DrawerLayout drawerLayout = actionBarDrawerToggle.b;
                    int drawerLockMode = drawerLayout.getDrawerLockMode(8388611);
                    if (drawerLayout.isDrawerVisible(8388611) && drawerLockMode != 2) {
                        drawerLayout.closeDrawer(8388611);
                    } else if (drawerLockMode != 1) {
                        drawerLayout.openDrawer(8388611);
                    }
                }
                break;
            case 2:
                e6 e6Var = (e6) obj;
                if (view == e6Var.o && (message3 = e6Var.q) != null) {
                    messageObtain = Message.obtain(message3);
                } else if (view != e6Var.s || (message2 = e6Var.u) == null) {
                    messageObtain = (view != e6Var.w || (message = e6Var.y) == null) ? null : Message.obtain(message);
                } else {
                    messageObtain = Message.obtain(message2);
                }
                if (messageObtain != null) {
                    messageObtain.sendToTarget();
                }
                e6Var.P.obtainMessage(1, e6Var.b).sendToTarget();
                break;
            case 3:
                BottomSheetDialog bottomSheetDialog = (BottomSheetDialog) obj;
                if (bottomSheetDialog.i && bottomSheetDialog.isShowing()) {
                    if (!bottomSheetDialog.k) {
                        TypedArray typedArrayObtainStyledAttributes = bottomSheetDialog.getContext().obtainStyledAttributes(new int[]{R.attr.windowCloseOnTouchOutside});
                        bottomSheetDialog.j = typedArrayObtainStyledAttributes.getBoolean(0, true);
                        typedArrayObtainStyledAttributes.recycle();
                        bottomSheetDialog.k = true;
                    }
                    if (bottomSheetDialog.j) {
                        bottomSheetDialog.cancel();
                    }
                    break;
                }
                break;
            case 4:
                zw0 zw0Var = (zw0) obj;
                yw0 yw0Var = zw0Var.f;
                yw0 yw0Var2 = yw0.YEAR;
                if (yw0Var == yw0Var2) {
                    zw0Var.g(yw0.DAY);
                } else if (yw0Var == yw0.DAY) {
                    zw0Var.g(yw0Var2);
                }
                break;
            case 5:
                MenuItemImpl itemData = ((NavigationBarItemView) view).getItemData();
                NavigationBarMenuView navigationBarMenuView = (NavigationBarMenuView) obj;
                if (!navigationBarMenuView.E.performItemAction(itemData, navigationBarMenuView.D, 0)) {
                    itemData.setChecked(true);
                }
                break;
            case 6:
                NavigationMenuItemView navigationMenuItemView = (NavigationMenuItemView) view;
                l51 l51Var = (l51) obj;
                d51 d51Var = l51Var.f;
                if (d51Var != null) {
                    d51Var.c = true;
                }
                MenuItemImpl itemData2 = navigationMenuItemView.getItemData();
                boolean zPerformItemAction = l51Var.d.performItemAction(itemData2, l51Var, 0);
                if (itemData2 != null && itemData2.isCheckable() && zPerformItemAction) {
                    l51Var.f.b(itemData2);
                } else {
                    z = false;
                }
                d51 d51Var2 = l51Var.f;
                if (d51Var2 != null) {
                    d51Var2.c = false;
                }
                if (z) {
                    l51Var.updateMenuView(false);
                }
                break;
            case 7:
                ((g) obj).c(((Integer) view.getTag(pg1.selection_type)).intValue());
                break;
            default:
                ((Toolbar) obj).collapseActionView();
                break;
        }
    }
}
