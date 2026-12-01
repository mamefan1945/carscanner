package mono.android.media;

import android.media.ImageReader;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ImageReader_OnImageAvailableListenerImplementor implements IGCUserPeer, ImageReader.OnImageAvailableListener {
    public static final String __md_methods = "n_onImageAvailable:(Landroid/media/ImageReader;)V:GetOnImageAvailable_Landroid_media_ImageReader_Handler:Android.Media.ImageReader+IOnImageAvailableListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.ImageReader+IOnImageAvailableListenerImplementor, Mono.Android", ImageReader_OnImageAvailableListenerImplementor.class, __md_methods);
    }

    public ImageReader_OnImageAvailableListenerImplementor() {
        if (getClass() == ImageReader_OnImageAvailableListenerImplementor.class) {
            TypeManager.Activate("Android.Media.ImageReader+IOnImageAvailableListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onImageAvailable(ImageReader imageReader);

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

    @Override // android.media.ImageReader.OnImageAvailableListener
    public void onImageAvailable(ImageReader imageReader) {
        n_onImageAvailable(imageReader);
    }
}
