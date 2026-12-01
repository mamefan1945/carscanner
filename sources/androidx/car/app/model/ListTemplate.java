package androidx.car.app.model;

import androidx.car.app.messaging.model.ConversationItem;
import defpackage.a2;
import defpackage.d2;
import defpackage.dt0;
import defpackage.in1;
import defpackage.jj1;
import defpackage.my1;
import defpackage.to;
import defpackage.vs;
import defpackage.yj;
import defpackage.zj;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class ListTemplate implements Template {
    static final int MAX_ALLOWED_ITEMS = 100;
    static final int MAX_MESSAGES_PER_CONVERSATION = 10;

    @Deprecated
    private final ActionStrip mActionStrip;
    private final List<Action> mActions;
    private final Header mHeader;

    @Deprecated
    private final Action mHeaderAction;
    private final boolean mIsLoading;
    private final List<SectionedItemList> mSectionedLists;
    private final ItemList mSingleList;

    @Deprecated
    private final CarText mTitle;

    public ListTemplate(Builder builder) {
        this.mIsLoading = builder.a;
        this.mTitle = builder.d;
        this.mHeaderAction = builder.e;
        this.mSingleList = builder.b;
        this.mSectionedLists = to.a(builder.c);
        this.mActionStrip = builder.f;
        this.mActions = to.a(builder.h);
        this.mHeader = builder.i;
    }

    public static List<SectionedItemList> getTruncatedCopy(List<SectionedItemList> list) {
        dt0 dt0Var = new dt0();
        ArrayList arrayList = new ArrayList();
        for (SectionedItemList sectionedItemList : list) {
            arrayList.add(SectionedItemList.create(truncate(sectionedItemList.getItemList(), dt0Var), sectionedItemList.getHeader().toCharSequence()));
            if (dt0Var.a <= 0) {
                break;
            }
        }
        return arrayList;
    }

    public static ItemList truncate(ItemList itemList, dt0 dt0Var) {
        ItemList.Builder builder = new ItemList.Builder(itemList);
        builder.clearItems();
        for (Item item : itemList.getItems()) {
            if (!(item instanceof ConversationItem)) {
                if (dt0Var.a < 1) {
                    break;
                }
                builder.addItem(item);
                dt0Var.a--;
            } else {
                ConversationItem conversationItem = (ConversationItem) item;
                if (dt0Var.a < 2) {
                    break;
                }
                vs vsVar = new vs(conversationItem);
                int i = dt0Var.a - 1;
                dt0Var.a = i;
                int iMin = Math.min(i, 10);
                int size = conversationItem.getMessages().size();
                int iMin2 = Math.min(size, iMin);
                vsVar.f = conversationItem.getMessages().subList(size - iMin2, size);
                builder.addItem(new ConversationItem(vsVar));
                dt0Var.a -= iMin2;
            }
        }
        return builder.build();
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof ListTemplate)) {
            return false;
        }
        ListTemplate listTemplate = (ListTemplate) obj;
        return this.mIsLoading == listTemplate.mIsLoading && Objects.equals(this.mTitle, listTemplate.mTitle) && Objects.equals(this.mHeaderAction, listTemplate.mHeaderAction) && Objects.equals(this.mSingleList, listTemplate.mSingleList) && Objects.equals(this.mSectionedLists, listTemplate.mSectionedLists) && Objects.equals(this.mActionStrip, listTemplate.mActionStrip) && Objects.equals(this.mActions, listTemplate.mActions) && Objects.equals(this.mHeader, listTemplate.mHeader);
    }

    @Deprecated
    public ActionStrip getActionStrip() {
        return this.mActionStrip;
    }

    public List<Action> getActions() {
        return this.mActions;
    }

    public Header getHeader() {
        Header header = this.mHeader;
        if (header != null) {
            return header;
        }
        if (this.mTitle == null && this.mHeaderAction == null && this.mActionStrip == null) {
            return null;
        }
        Header.Builder builder = new Header.Builder();
        CarText carText = this.mTitle;
        if (carText != null) {
            builder.setTitle(carText);
        }
        Action action = this.mHeaderAction;
        if (action != null) {
            builder.setStartHeaderAction(action);
        }
        ActionStrip actionStrip = this.mActionStrip;
        if (actionStrip != null) {
            Iterator<Action> it = actionStrip.getActions().iterator();
            while (it.hasNext()) {
                builder.addEndHeaderAction(it.next());
            }
        }
        return builder.build();
    }

    @Deprecated
    public Action getHeaderAction() {
        return this.mHeaderAction;
    }

    public List<SectionedItemList> getSectionedLists() {
        List<SectionedItemList> list = this.mSectionedLists;
        return list != null ? list : Collections.EMPTY_LIST;
    }

    public ItemList getSingleList() {
        return this.mSingleList;
    }

    @Deprecated
    public CarText getTitle() {
        return this.mTitle;
    }

    public int hashCode() {
        return Objects.hash(Boolean.valueOf(this.mIsLoading), this.mTitle, this.mHeaderAction, this.mSingleList, this.mSectionedLists, this.mActionStrip, this.mHeader);
    }

    public boolean isLoading() {
        return this.mIsLoading;
    }

    public Builder toBuilder() {
        return new Builder(this);
    }

    public String toString() {
        return "ListTemplate";
    }

    private ListTemplate() {
        this.mIsLoading = false;
        this.mTitle = null;
        this.mHeaderAction = null;
        this.mSingleList = null;
        List list = Collections.EMPTY_LIST;
        this.mSectionedLists = list;
        this.mActionStrip = null;
        this.mActions = list;
        this.mHeader = null;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public boolean a;
        public ItemList b;
        public final ArrayList c;
        public CarText d;
        public Action e;
        public ActionStrip f;
        public boolean g;
        public final ArrayList h;
        public Header i;

        public Builder(ListTemplate listTemplate) {
            this.a = listTemplate.isLoading();
            this.e = listTemplate.getHeaderAction();
            this.d = listTemplate.getTitle();
            this.b = listTemplate.getSingleList();
            this.c = new ArrayList(listTemplate.getSectionedLists());
            this.f = listTemplate.getActionStrip();
            this.h = new ArrayList(listTemplate.getActions());
            this.i = listTemplate.getHeader();
        }

        public Builder addAction(Action action) {
            ArrayList arrayList = this.h;
            ArrayList arrayList2 = new ArrayList(arrayList);
            Objects.requireNonNull(action);
            arrayList2.add(action);
            d2.ACTIONS_CONSTRAINTS_FAB.a(arrayList2);
            arrayList.add(action);
            return this;
        }

        public Builder addSectionedList(SectionedItemList sectionedItemList) {
            Objects.requireNonNull(sectionedItemList);
            if (sectionedItemList.getHeader().toString().length() == 0) {
                jj1.h("Header cannot be empty");
                return null;
            }
            ItemList itemList = sectionedItemList.getItemList();
            boolean z = itemList.getOnSelectedDelegate() != null;
            if (!this.g) {
                ArrayList arrayList = this.c;
                if (!z || arrayList.isEmpty()) {
                    this.g = z;
                    if (itemList.getItems().isEmpty()) {
                        jj1.h("List cannot be empty");
                        return null;
                    }
                    if (itemList.getOnItemVisibilityChangedDelegate() != null) {
                        jj1.h("OnItemVisibilityChangedListener in the list is disallowed");
                        return null;
                    }
                    this.b = null;
                    arrayList.add(sectionedItemList);
                    return this;
                }
            }
            jj1.h("A selectable list cannot be added alongside any other lists");
            return null;
        }

        public ListTemplate build() {
            ItemList itemList = this.b;
            int i = 0;
            ArrayList arrayList = this.c;
            boolean z = (itemList == null && arrayList.isEmpty()) ? false : true;
            if (this.a == z) {
                my1.k("Template is in a loading state but lists are added, or vice versa");
                return null;
            }
            if (z) {
                if (arrayList.isEmpty()) {
                    ItemList itemList2 = this.b;
                    if (itemList2 != null) {
                        in1 in1Var = in1.ROW_LIST_CONSTRAINTS_FULL_LIST;
                        in1Var.getClass();
                        if (itemList2.getOnSelectedDelegate() != null && !in1Var.c) {
                            jj1.h("Selectable lists are not allowed");
                            return null;
                        }
                        in1Var.a(itemList2.getItems());
                    }
                } else {
                    in1 in1Var2 = in1.ROW_LIST_CONSTRAINTS_FULL_LIST;
                    in1Var2.getClass();
                    ArrayList arrayList2 = new ArrayList();
                    int size = arrayList.size();
                    while (i < size) {
                        Object obj = arrayList.get(i);
                        i++;
                        ItemList itemList3 = ((SectionedItemList) obj).getItemList();
                        if (itemList3.getOnSelectedDelegate() != null && !in1Var2.c) {
                            jj1.h("Selectable lists are not allowed");
                            return null;
                        }
                        arrayList2.addAll(itemList3.getItems());
                    }
                    in1Var2.a(arrayList2);
                }
            }
            if (arrayList.isEmpty()) {
                ItemList itemList4 = this.b;
                if (itemList4 != null) {
                    this.b = ListTemplate.truncate(itemList4, new dt0());
                }
            } else {
                List<SectionedItemList> truncatedCopy = ListTemplate.getTruncatedCopy(arrayList);
                arrayList.clear();
                arrayList.addAll(truncatedCopy);
            }
            return new ListTemplate(this);
        }

        public Builder clearSectionedLists() {
            this.c.clear();
            return this;
        }

        @Deprecated
        public Builder setActionStrip(ActionStrip actionStrip) {
            d2 d2Var = d2.ACTIONS_CONSTRAINTS_SIMPLE;
            Objects.requireNonNull(actionStrip);
            d2Var.a(actionStrip.getActions());
            this.f = actionStrip;
            return this;
        }

        public Builder setHeader(Header header) {
            if (header.getStartHeaderAction() != null) {
                this.e = header.getStartHeaderAction();
            }
            if (header.getTitle() != null) {
                this.d = header.getTitle();
            }
            if (!header.getEndHeaderActions().isEmpty()) {
                a2 a2Var = new a2();
                Iterator<Action> it = header.getEndHeaderActions().iterator();
                while (it.hasNext()) {
                    a2Var.a(it.next());
                }
                this.f = a2Var.b();
            }
            this.i = header;
            return this;
        }

        @Deprecated
        public Builder setHeaderAction(Action action) {
            d2 d2Var = d2.ACTIONS_CONSTRAINTS_HEADER;
            Objects.requireNonNull(action);
            d2Var.a(Collections.singletonList(action));
            this.e = action;
            return this;
        }

        public Builder setLoading(boolean z) {
            this.a = z;
            return this;
        }

        public Builder setSingleList(ItemList itemList) {
            Objects.requireNonNull(itemList);
            this.b = itemList;
            this.c.clear();
            this.g = false;
            return this;
        }

        @Deprecated
        public Builder setTitle(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            CarText carTextCreate = CarText.create(charSequence);
            this.d = carTextCreate;
            zj.TEXT_ONLY.b(carTextCreate);
            return this;
        }

        public Builder() {
            this.c = new ArrayList();
            this.h = new ArrayList();
        }
    }
}
