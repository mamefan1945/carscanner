package crc6452ffdc5b34af3a0f;

import android.view.View;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ClearButtonClickListener implements IGCUserPeer, View.OnClickListener {
    public static final String __md_methods = "n_onClick:(Landroid/view/View;)V:GetOnClick_Landroid_view_View_Handler:Android.Views.View+IOnClickListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.ClearButtonClickListener, Microsoft.Maui", ClearButtonClickListener.class, "n_onClick:(Landroid/view/View;)V:GetOnClick_Landroid_view_View_Handler:Android.Views.View+IOnClickListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n");
    }

    public ClearButtonClickListener(MauiMaterialSearchBarTextInputLayout mauiMaterialSearchBarTextInputLayout) {
        if (getClass() == ClearButtonClickListener.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.ClearButtonClickListener, Microsoft.Maui", "Microsoft.Maui.Platform.MauiMaterialSearchBarTextInputLayout, Microsoft.Maui", this, new Object[]{mauiMaterialSearchBarTextInputLayout});
        }
    }

    private native void n_onClick(View view);

    @Override // mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // android.view.View.OnClickListener
    public void onClick(View view) {
        n_onClick(view);
    }

    public ClearButtonClickListener() {
        if (getClass() == ClearButtonClickListener.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.ClearButtonClickListener, Microsoft.Maui", "", this, new Object[0]);
        }
    }
}
