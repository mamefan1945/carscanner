package mono.android.app;

import android.app.WallpaperColors;
import android.app.WallpaperManager$OnColorsChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WallpaperManager_OnColorsChangedListenerImplementor implements IGCUserPeer, WallpaperManager$OnColorsChangedListener {
    public static final String __md_methods = "n_onColorsChanged:(Landroid/app/WallpaperColors;I)V:GetOnColorsChanged_Landroid_app_WallpaperColors_IHandler:Android.App.WallpaperManager+IOnColorsChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.App.WallpaperManager+IOnColorsChangedListenerImplementor, Mono.Android", WallpaperManager_OnColorsChangedListenerImplementor.class, __md_methods);
    }

    public WallpaperManager_OnColorsChangedListenerImplementor() {
        if (getClass() == WallpaperManager_OnColorsChangedListenerImplementor.class) {
            TypeManager.Activate("Android.App.WallpaperManager+IOnColorsChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onColorsChanged(WallpaperColors wallpaperColors, int i);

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

    public void onColorsChanged(WallpaperColors wallpaperColors, int i) {
        n_onColorsChanged(wallpaperColors, i);
    }
}
