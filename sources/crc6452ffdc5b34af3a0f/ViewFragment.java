package crc6452ffdc5b34af3a0f;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.fragment.app.Fragment;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ViewFragment extends Fragment implements IGCUserPeer {
    public static final String __md_methods = "n_onCreateView:(Landroid/view/LayoutInflater;Landroid/view/ViewGroup;Landroid/os/Bundle;)Landroid/view/View;:GetOnCreateView_Landroid_view_LayoutInflater_Landroid_view_ViewGroup_Landroid_os_Bundle_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.ViewFragment, Microsoft.Maui", ViewFragment.class, __md_methods);
    }

    public ViewFragment(int i) {
        super(i);
        if (getClass() == ViewFragment.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.ViewFragment, Microsoft.Maui", "System.Int32, System.Private.CoreLib", this, new Object[]{Integer.valueOf(i)});
        }
    }

    private native View n_onCreateView(LayoutInflater layoutInflater, ViewGroup viewGroup, Bundle bundle);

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

    @Override // androidx.fragment.app.Fragment
    public View onCreateView(LayoutInflater layoutInflater, ViewGroup viewGroup, Bundle bundle) {
        return n_onCreateView(layoutInflater, viewGroup, bundle);
    }

    public ViewFragment() {
        if (getClass() == ViewFragment.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.ViewFragment, Microsoft.Maui", "", this, new Object[0]);
        }
    }

    public ViewFragment(View view) {
        if (getClass() == ViewFragment.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.ViewFragment, Microsoft.Maui", "Android.Views.View, Mono.Android", this, new Object[]{view});
        }
    }
}
