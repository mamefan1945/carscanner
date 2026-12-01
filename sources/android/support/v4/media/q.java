package android.support.v4.media;

import android.media.browse.MediaBrowser;
import android.os.Bundle;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class q extends MediaBrowser.SubscriptionCallback {
    public final /* synthetic */ MediaBrowserCompat.SubscriptionCallback a;

    public q(MediaBrowserCompat.SubscriptionCallback subscriptionCallback) {
        this.a = subscriptionCallback;
    }

    @Override // android.media.browse.MediaBrowser.SubscriptionCallback
    public final void onChildrenLoaded(String str, List list) {
        List<MediaBrowserCompat.MediaItem> listSubList;
        MediaBrowserCompat.SubscriptionCallback subscriptionCallback = this.a;
        WeakReference weakReference = subscriptionCallback.c;
        p pVar = weakReference == null ? null : (p) weakReference.get();
        if (pVar == null) {
            subscriptionCallback.onChildrenLoaded(str, MediaBrowserCompat.MediaItem.fromMediaItemList(list));
            return;
        }
        List<MediaBrowserCompat.MediaItem> listFromMediaItemList = MediaBrowserCompat.MediaItem.fromMediaItemList(list);
        ArrayList arrayList = pVar.a;
        ArrayList arrayList2 = pVar.b;
        for (int i = 0; i < arrayList.size(); i++) {
            Bundle bundle = (Bundle) arrayList2.get(i);
            if (bundle == null) {
                subscriptionCallback.onChildrenLoaded(str, listFromMediaItemList);
            } else {
                if (listFromMediaItemList == null) {
                    listSubList = null;
                } else {
                    int i2 = bundle.getInt(MediaBrowserCompat.EXTRA_PAGE, -1);
                    int i3 = bundle.getInt(MediaBrowserCompat.EXTRA_PAGE_SIZE, -1);
                    if (i2 == -1 && i3 == -1) {
                        listSubList = listFromMediaItemList;
                    } else {
                        int i4 = i3 * i2;
                        int size = i4 + i3;
                        if (i2 < 0 || i3 < 1 || i4 >= listFromMediaItemList.size()) {
                            listSubList = Collections.EMPTY_LIST;
                        } else {
                            if (size > listFromMediaItemList.size()) {
                                size = listFromMediaItemList.size();
                            }
                            listSubList = listFromMediaItemList.subList(i4, size);
                        }
                    }
                }
                subscriptionCallback.onChildrenLoaded(str, listSubList, bundle);
            }
        }
    }

    @Override // android.media.browse.MediaBrowser.SubscriptionCallback
    public final void onError(String str) {
        this.a.onError(str);
    }
}
